using System.IO;
using UnityEngine;

namespace OceanRush
{
    // A single skinned surface driven by the existing deck-local RiderPose targets.
    internal sealed class MayaRig
    {
        public readonly GameObject Root;
        public readonly Mesh Skin;
        public readonly Material Fabric;
        readonly Transform[] joints=new Transform[18];
        readonly Vector3[] bind=new Vector3[18];
        readonly Transform[] feet;
        internal Vector3 Crown=>joints[3].position+Vector3.up*.33f;

        public MayaRig(Transform body)
        {
            feet=new[]{body.Find("Rear foot"),body.Find("Front foot")};
            Root=new GameObject("Maya rig");
            Root.transform.SetParent(body,false);
            using var input=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("MayaBody").bytes));
            Vector3 Point()=>new Vector3(input.ReadSingle(),input.ReadSingle(),input.ReadSingle());
            int count=input.ReadInt32();
            var indices=new int[input.ReadInt32()];
            var poses=new Matrix4x4[joints.Length];
            string[] centre={"Pelvis","Spine","Neck","Head"};
            string[] side={"Thigh","Shin","Foot","Shoulder","Forearm","Hand","Fingers"};
            for(int i=0;i<joints.Length;i++)
            {
                string name=i<4?centre[i]:side[(i-4)%7]+(i<11?" R":" L");
                joints[i]=new GameObject(name).transform;
                joints[i].SetParent(Root.transform,false);
                bind[i]=Point();
                poses[i]=Matrix4x4.Translate(-bind[i]);
            }
            var positions=new Vector3[count];
            var normals=new Vector3[count];
            var uv=new Vector2[count];
            var weights=new BoneWeight[count];
            for(int i=0;i<count;i++)
            {
                positions[i]=Point();
                normals[i]=Point();
                uv[i]=new Vector2(input.ReadSingle(),input.ReadSingle());
                int a=input.ReadByte(),b=input.ReadByte();
                float t=input.ReadSingle();
                if(t>.5f){(a,b)=(b,a);t=1-t;}
                weights[i]=new BoneWeight{boneIndex0=a,boneIndex1=b,weight0=1-t,weight1=t};
            }
            for(int i=0;i<indices.Length;i++)indices[i]=input.ReadUInt16();
            Skin=new Mesh{name="Maya",vertices=positions,normals=normals,uv=uv,triangles=indices,
                bindposes=poses,boneWeights=weights};
            Fabric=new Material(Resources.Load<Shader>("MayaSunsetFabric"))
                {mainTexture=Resources.Load<Texture2D>("MayaSunset")};
            var renderer=Root.AddComponent<SkinnedMeshRenderer>();
            renderer.sharedMesh=Skin;
            renderer.sharedMaterial=Fabric;
            renderer.bones=joints;
            renderer.rootBone=Root.transform;
            renderer.quality=SkinQuality.Bone2;
            renderer.localBounds=new Bounds(Vector3.up*.85f,new Vector3(3,2.8f,3));
        }

        void Place(int i,Vector3 p,Quaternion q)=>joints[i].SetLocalPositionAndRotation(p,q);

        Vector3 Ankle(int side)
        {
            var foot=feet[side];
            return foot.localPosition+foot.localRotation*new Vector3(-.065f,.042f,0);
        }

        void Leg(int k,Vector3 hip,Vector3 ankle,Vector3 pole,Quaternion foot)
        {
            var knee=KaiRig.Bend(hip,ankle,pole,.38f,.38f);
            Place(k,hip,Quaternion.FromToRotation(Vector3.down,knee-hip));
            Place(k+1,knee,Quaternion.FromToRotation(Vector3.down,ankle-knee));
            Place(k+2,ankle,foot);
        }

        void Arm(int k,int s,Vector3 shoulder,Vector3 elbow,Vector3 wrist,Quaternion palm,float curl)
        {
            var axis=Vector3.forward*s;
            Place(k+3,shoulder,Quaternion.FromToRotation(axis,elbow-shoulder));
            Place(k+4,elbow,Quaternion.FromToRotation(axis,wrist-elbow));
            Place(k+5,wrist,palm);
            Place(k+6,wrist+palm*(bind[k+6]-bind[k+5]),palm*Quaternion.Euler(s*curl,0,0));
        }

        // A compact stance for the portrait. Both elbows stay beside the ribs.
        // Keep the gaze on the initial view so a shop drag can reveal the profile.
        internal void LobbyPose(float time)
        {
            float shift=Mathf.Sin(time*1.45f),breath=Mathf.Sin(time*2.2f);
            var pelvis=new Vector3(-.105f,.746f+.009f*breath,-.064f+.023f*shift);
            var hips=Quaternion.Euler(0,-10,0);
            var spine=Quaternion.FromToRotation(Vector3.up,new Vector3(.30f,.96f,.19f+.05f*shift))*
                Quaternion.Euler(0,-24-3*shift,0);
            var neck=pelvis+spine*bind[2];
            var skull=neck+new Vector3(.028f,.095f,.02f);
            Place(0,pelvis,hips);
            Place(1,pelvis,spine);
            Place(2,neck,Quaternion.FromToRotation(Vector3.up,skull-neck));
            Place(3,skull,Quaternion.Euler(-4+2*shift,-51+2*shift,6+breath));
            for(int i=0;i<2;i++)
            {
                int k=4+7*i,s=2*i-1;
                Leg(k,pelvis+hips*bind[k],Ankle(i),new Vector3(1,0,i==0?-.08f:.78f),feet[i].localRotation);
                var shoulder=pelvis+spine*bind[k+3];
                var wrist=pelvis+(i==0?new Vector3(.31f,-.104f,-.18f):
                    new Vector3(.375f,.20f+.018f*breath,.365f+.018f*shift));
                var pole=i==0?new Vector3(-1,-.2f,-.44f):new Vector3(-.48f,-1,.31f);
                var direction=i==0?new Vector3(.36f,-1,.08f):new Vector3(1,.09f,-.08f);
                var palm=Quaternion.FromToRotation(Vector3.forward*s,direction)*
                    Quaternion.Euler(0,0,i==0?-55:-24);
                Arm(k,s,shoulder,KaiRig.Bend(shoulder,wrist,pole,.26f,.26f),wrist,palm,i==0?8:0);
            }
        }

        public void Pose(SurfMotion m,Vector3 pelvis,Vector3 collar,Transform head,Transform[] shin,
            Transform[] hands,float crouch,float lean,float fall,float victory)
        {
            var hips=Quaternion.Euler(0,-6-5*lean,0);
            var spine=Quaternion.FromToRotation(Vector3.up,collar-pelvis)*Quaternion.Euler(0,-15-8*lean,0);
            // Counter the bank from the waist up. The feet and knee guides
            // stay deck-local, and the eyes follow the horizon through the carve.
            float surf=m.Profile.Traverse && !m.Flying && !m.Landing.Fallen ? 1-victory : 0;
            var up=Root.transform.InverseTransformDirection(Vector3.up);
            float bank=Mathf.Atan2(-up.x,up.y)*Mathf.Rad2Deg*surf;
            var balance=Quaternion.Euler(18*lean*surf,0,.58f*bank);
            spine=balance*spine;
            Place(0,pelvis,hips);
            Place(1,pelvis,spine);
            var neck=pelvis+spine*bind[2];
            var gaze=head.localRotation*Quaternion.Euler(3*lean,0,6+3*crouch);
            var skull=head.localPosition-gaze*(Vector3.up*.07f);
            skull=Vector3.Lerp(skull,neck+balance*(skull-collar),surf);
            gaze=Quaternion.Euler(0,19*surf,.93f*bank)*gaze;
            Place(2,neck,Quaternion.FromToRotation(Vector3.up,skull-neck));
            Place(3,skull,gaze);
            for(int i=0;i<2;i++)
            {
                int k=4+7*i,s=2*i-1;
                var hip=pelvis+hips*bind[k];
                var ankle=Ankle(i);
                var kneeGuide=shin[i].localPosition+shin[i].localRotation*(Vector3.up*shin[i].localScale.y);
                var pole=kneeGuide-(hip+ankle)*.5f;
                // Open the leading knee to clear the ribcage in the toe-side tuck.
                if(i==1 && m.Grabbing && !m.HeelSide)pole=new Vector3(.1f,0,.65f);
                Leg(k,hip,ankle,pole,feet[i].localRotation);

                // Keep the back hand low and the leading elbow soft. Blend out
                // the offset during salutes and falls. A grab pins the fingertips.
                bool grab=m.Grabbing && i==(m.HeelSide?0:1);
                var shoulder=pelvis+spine*bind[k+3];
                var target=hands[i].localPosition;
                var relax=i==0?new Vector3(-.18f,-.25f,.14f):new Vector3(-.06f,-.045f,-.115f);
                target+=relax*(1-Mathf.Max(victory,fall))*(1-.35f*crouch);
                if(i==0)target+=new Vector3(0,.125f,-.14f)*surf;
                target=pelvis+balance*(target-pelvis);
                if(m.Grabbing && !grab)target=shoulder+new Vector3(.07f,.19f,.42f*s);
                if(grab)target=hands[i].localPosition+Vector3.up*.146f+Vector3.forward*(.032f*s);
                var wrist=shoulder+Vector3.ClampMagnitude(target-shoulder,.514f);
                var elbow=KaiRig.Bend(shoulder,wrist,grab?new Vector3(.62f*s,0,s):
                    new Vector3(-.53f,-1,.35f*s),.26f,.26f);
                var axis=Vector3.forward*s;
                var direction=grab?Vector3.down:((wrist-elbow).normalized+Vector3.down*.28f).normalized;
                var palm=Quaternion.FromToRotation(axis,direction)*Quaternion.Euler(0,0,grab?0:-17);
                Arm(k,s,shoulder,elbow,wrist,palm,grab?28:0);
            }
        }
    }
}
