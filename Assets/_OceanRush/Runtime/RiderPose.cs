using UnityEngine;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("OceanRush.Tests")]

namespace OceanRush
{
    internal sealed class RiderPose
    {
        private readonly Transform hip, chest, neck, head;
        internal static readonly float[] Build={.93f,1.09f,.88f,1.02f,.97f,1.15f};
        public int Style;
        internal KaiRig Kai;
        public float Edge=.28f,RearEdge=.28f;
        private readonly Transform[] shin, thigh, sleeve, arm, hand;
        private float crouch,lean;

        public RiderPose(Transform body)
        {
            hip=body.Find("Shorts"); chest=body.Find("Rash guard"); neck=body.Find("Collar");
            head=body.Find("Head");
            Transform[] Pair(string name) => new[]{body.Find(name+" L"),body.Find(name+" R")};
            shin=Pair("Shin"); thigh=Pair("Board shorts"); sleeve=Pair("Sleeve");
            arm=Pair("Forearm"); hand=Pair("Hand");
        }

        private static void Bone(Transform part,Vector3 a,Vector3 b)
        {
            part.localPosition=(a+b)*.5f;
            part.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);
            var scale=part.localScale;
            scale.y=(b-a).magnitude*.5f;
            part.localScale=scale;
        }

        public void Update(SurfMotion m,float impact,float dt)
        {
            float target=m.Grabbing?1.45f:m.Flying ? .76f : Mathf.Max(impact,m.NearCrest?.84f:Mathf.Max(m.Skills.Compression*.89f,m.Boosting?.54f:.13f));
            crouch=Mathf.Lerp(crouch,target,dt==0?1:1-Mathf.Exp(-12*dt));
            lean=Mathf.Lerp(lean,m.Steering*(m.Flying?.52f:1),dt==0?1:1-Mathf.Exp(-9*dt));
            float size=Build[Style],stance=(Style-2.5f)*.014f;
            var h=new Vector3(-.085f-.06f*crouch+.057f*lean,.78f-.19f*crouch+stance,-.075f-.055f*m.Trim+stance);
            var n=h+new Vector3(.15f+.135f*crouch+.138f*lean,.49f-.08f*crouch+.35f*stance,.145f+stance);
            if(Style==1 && Kai!=null)
            {
                Kai.Pose(m,crouch,lean,Edge,RearEdge);
                return;
            }
            hip.localPosition=h;
            Bone(chest,h+Vector3.up*.05f,n-Vector3.up*.055f);
            Bone(neck,n-Vector3.up*.06f,n+Vector3.up*.08f);
            head.localPosition=n+new Vector3(.035f,.167f,.035f);
            head.localRotation=Quaternion.Euler(0,-37-Style*4-12*m.Steering,-5*crouch);
            for(int i=0;i<2;i++)
            {
                int s=i*2-1;
                var ankle=new Vector3(-.025f,.15f,s*.42f);
                var knee=new Vector3((i==1?.14f:.22f)+.102f*crouch+.04f*lean,.46f-.085f*crouch,s*(i==1?.48f:.27f));
                Bone(shin[i],ankle,knee);
                Bone(thigh[i],knee,h+Vector3.forward*(s*.11f));
                var shoulder=n+new Vector3(-.045f,-.085f,s*.137f*size);
                var elbow=shoulder+new Vector3(i==1?.045f:.21f,-.13f+.17f*s*lean,s*(.26f-.06f*crouch));
                var palm=elbow+new Vector3(.14f,.06f-.18f*crouch+.12f*lean*s,s*(.24f-.07f*crouch));
                if(m.Grabbing && i==(m.HeelSide?0:1))
                {
                    palm=new Vector3(m.HeelSide?-RearEdge:Edge,.044f,m.HeelSide?-.21f:.21f);
                    elbow=(palm+shoulder)*.5f+new Vector3(.16f,.015f,.08f);
                }

                Bone(sleeve[i],shoulder,elbow);
                Bone(arm[i],elbow,palm);
                hand[i].localPosition=palm;
                hand[i].localRotation=Quaternion.LookRotation((palm-elbow).normalized,Vector3.up);
            }
        }
    }
}
