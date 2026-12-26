using UnityEngine;

namespace OceanRush
{
    internal sealed class RiderPose
    {
        private readonly Transform hip, chest, neck, head, hair, bun;
        private readonly Transform[] shin, thigh, sleeve, arm, hand;
        private float crouch;

        public RiderPose(Transform body)
        {
            hip=body.Find("Shorts"); chest=body.Find("Rash guard"); neck=body.Find("Collar");
            head=body.Find("Head"); hair=body.Find("Hair"); bun=body.Find("Bun");
            Transform[] Pair(string name) => new[]{body.Find(name+" L"),body.Find(name+" R")};
            shin=Pair("Shin"); thigh=Pair("Board shorts"); sleeve=Pair("Sleeve");
            arm=Pair("Forearm"); hand=Pair("Hand");
        }

        private static void Bone(Transform part,Vector3 a,Vector3 b)
        {
            part.localPosition=(a+b)*.5f;
            part.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);
            var scale=part.localScale;
            scale.y=((b-a).magnitude+scale.x*.78f)*.5f;
            part.localScale=scale;
        }

        public void Update(SurfMotion m,float impact,float dt)
        {
            float target=m.Flying ? .76f : Mathf.Max(impact,m.NearCrest?.84f:m.Boosting?.54f:.13f);
            crouch=Mathf.Lerp(crouch,target,dt==0?1:1-Mathf.Exp(-12*dt));
            var h=new Vector3(-.085f-.06f*crouch,.78f-.19f*crouch,-.075f-.055f*m.Trim);
            var n=h+new Vector3(.15f+.135f*crouch+.105f*m.Steering,.49f-.08f*crouch,.18f);
            hip.localPosition=h;
            Bone(chest,h+Vector3.up*.1f,n-Vector3.up*.09f);
            Bone(neck,n-Vector3.up*.06f,n+Vector3.up*.08f);
            head.localPosition=n+new Vector3(.035f,.18f,.035f);
            hair.localPosition=head.localPosition+new Vector3(-.02f,.075f,-.03f);
            bun.localPosition=head.localPosition+new Vector3(-.05f,.18f,-.12f);
            for(int i=0;i<2;i++)
            {
                int s=i*2-1;
                var ankle=new Vector3(-.025f,.15f,s*.42f);
                var knee=new Vector3((i==1?.14f:.22f)+.102f*crouch,.46f-.085f*crouch,s*(i==1?.48f:.27f));
                Bone(shin[i],ankle,knee);
                Bone(thigh[i],knee,h+Vector3.forward*(s*.11f));
                var shoulder=n+new Vector3(-.045f,-.085f,s*.139f);
                var elbow=shoulder+new Vector3(i==1?.045f:.21f,-.13f+.10f*s*m.Steering,s*(.26f-.06f*crouch));
                var palm=elbow+new Vector3(.14f,.06f-.18f*crouch,s*(.24f-.07f*crouch));
                Bone(sleeve[i],shoulder,elbow);
                Bone(arm[i],elbow,palm);
                hand[i].localPosition=palm;
            }
        }
    }
}
