using UnityEngine;

namespace OceanRush
{
    internal sealed class Spill
    {
        private readonly Transform[] drops=new Transform[48];
        private readonly AudioSource source;
        private readonly AudioClip clip;
        private readonly Transform root;
        private Vector3 origin,drift;
        private Quaternion roll;
        private BreakProfile profile;
        private float time,side;
        public float Age { get; private set; }

        public Spill(Transform parent,Material foam)
        {
            root=new GameObject("Splash").transform;
            root.SetParent(parent,false);
            source=root.gameObject.AddComponent<AudioSource>();
            source.playOnAwake=false;
            source.spatialBlend=0;
            // Short burst of filtered noise and damped air bubbles, generated once.
            const int rate=22050;
            float[] buffer=new float[rate*2];
            var random=new System.Random(17);
            float filtered=0;
            for(int i=0;i<buffer.Length;i++)
            {
                float t=i/(float)rate;
                filtered+=((float)random.NextDouble()*2-1-filtered)*Mathf.Lerp(.85f,.045f,t*3);
                float cycle=t%.143f;
                buffer[i]=(.65f*filtered*Mathf.Exp(-t*1.7f)+.075f*Mathf.Sin(cycle*(1600+cycle*2800))*Mathf.Exp(-cycle*38))
                    *Mathf.Clamp01((2-t)*3);
            }
            clip=AudioClip.Create("Breaking water",buffer.Length,1,rate,false);
            clip.SetData(buffer,0);
            for(int i=0;i<drops.Length;i++)
            {
                var drop=GameObject.CreatePrimitive(PrimitiveType.Sphere);
                drop.GetComponent<Collider>().enabled=false;
                drop.GetComponent<MeshRenderer>().sharedMaterial=foam;
                drops[i]=drop.transform;
                drops[i].SetParent(root,false);
            }
            root.gameObject.SetActive(false);
        }

        public void Begin(Pose pose,SurfMotion motion)
        {
            origin=pose.position;roll=pose.rotation;
            profile=motion.Profile;time=(float)motion.Time;
            side=motion.Steering==0?Mathf.Sign(motion.Trim):Mathf.Sign(motion.Steering);
            drift=new Vector3(side*(.6f+motion.Landing.Error*.011f),0,motion.EntrySpeed*.33f);
            root.gameObject.SetActive(true);
            source.PlayOneShot(clip);
        }

        public void Mute(bool value)=>source.mute=value;
        public void Reset()
        {
            Age=0;
            Shader.SetGlobalFloat("_LensWater",0);
            source.Stop();
            root.gameObject.SetActive(false);
        }

        public void Animate(float dt,Transform board,Transform body,Camera view,Transform sky)
        {
            Age=Mathf.Min(Age+dt,2);
            float t=Age;
            float blend=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.25f,1.12f,t));
            float travel=1-Mathf.Exp(-1.7f*t);
            var rail=origin+(drift+Vector3.right*(side*.85f))*travel;
            var surface=Swell.Board(rail,side*.64f,time,1,profile);
            board.position=surface.position+Vector3.up*(.26f*Mathf.Sin(7*t)*Mathf.Exp(-1.4f*t));
            board.rotation=Quaternion.Slerp(roll,surface.rotation*Quaternion.Euler(0,side*42*travel,11*Mathf.Sin(6*t)),travel);
            body.position=origin+new Vector3(-drift.x*travel,-1.7f*t+.44f*Mathf.Sin(3*t),drift.z*.64f*travel);
            body.rotation=roll*Quaternion.Euler(56*t,side*15,side*85*travel);
            for(int i=0;i<drops.Length;i++)
            {
                float a=i*2.39996f;
                var dir=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                bool bubble=i>=24;
                float rise=(t*1.9f+i*.61f)%3.6f;
                float y=bubble?rise-3.7f:t*(3+i%6*.56f-6.4f*t);
                drops[i].position=origin+(bubble?new Vector3(-drift.x,0,drift.z*.64f)*travel:Vector3.zero)+dir*(bubble?.43f+i%7*.095f:t*(1+i%5*.6f))
                    +Vector3.up*y+Vector3.forward*(bubble?0:t*.36f);
                drops[i].localScale=Vector3.one*(bubble?.022f+.018f*(i%5):.055f+.023f*(i%4));
            }
            var aim=body.TransformPoint(Vector3.up*.72f);
            var eye=aim+Vector3.Lerp(new Vector3(3.2f,2.1f,-4),new Vector3(2.3f,.38f,-3.6f),blend);
            view.fieldOfView=49;
            view.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(aim-eye));
            sky.position=eye;
            Shader.SetGlobalFloat("_OceanDive",blend);
            Shader.SetGlobalFloat("_LensWater",Mathf.Clamp01(1.35f-t*1.45f));
        }
        public void Dispose() { Object.Destroy(clip); }
    }
}
