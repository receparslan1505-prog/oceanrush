using UnityEngine;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("OceanRush.Tests")]

namespace OceanRush
{
    internal sealed class RiderPose
    {
        private readonly Transform hip, chest, neck, head;
        internal static readonly float[] Build={.93f,1.09f,.88f,1.02f,.97f,1.15f};
        public int Style;
        public float Victory;
        static readonly float[] Rest={.06f,.15f,.04f,.22f,.12f,.26f};
        static readonly float[] Salute={1,1,.72f,.08f,1,.82f};
        internal KaiRig Kai;
        internal MayaRig Maya;
        public float Edge=.28f,RearEdge=.28f;
        private readonly Transform[] shin, thigh, sleeve, arm, hand;
        private float crouch,lean,previousCross,recovery,fall;
        static readonly float[] Torso={1.02f,1,.91f,1.1f,1.055f,1.14f};
        static readonly float[] Shoulders={.92f,1,.87f,1.04f,.98f,1.13f};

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
            if(dt==0){recovery=fall=previousCross=0;}
            float force=dt>0?Mathf.Clamp((m.CrossSpeed-previousCross)/(23*dt),-1,1):0;
            previousCross=m.CrossSpeed;
            if(!m.Landing.Fallen && impact>.45f && m.Landing.Error>=20)recovery=1;
            recovery=Mathf.MoveTowards(recovery,0,dt*2.1f);
            fall=m.Landing.Fallen?Mathf.MoveTowards(fall,1,dt*3.8f):0;
            float counter=recovery*Mathf.Sin(recovery*6.28f);
            Shader.SetGlobalFloat("_SuitWet",Mathf.Clamp01(.23f+.024f*m.Speed+m.Skills.Spray+fall+m.Jet*.24f));
            float target=m.Landing.Fallen?.2f+fall:m.Grabbing?1.45f:m.Flying ? .76f : Mathf.Max(impact,m.NearCrest?.84f:Mathf.Max(m.Skills.Compression*.89f,m.Boosting?.54f:.13f));
            crouch=Mathf.Lerp(crouch,Mathf.Lerp(target+Rest[Style],.075f,Victory),dt==0?1:1-Mathf.Exp(-12*dt));
            float load=m.Flying?.52f*m.Steering:Mathf.Clamp(.71f*m.Steering+.36f*force+.38f*m.Skills.Carve-.43f*counter+fall,-1,1);
            lean=Mathf.Lerp(lean,load,dt==0?1:1-Mathf.Exp(-9*dt));
            float size=Build[Style],stance=(Style-2.5f)*.014f;
            var h=new Vector3(-.085f-.06f*crouch+.057f*lean,.78f-.19f*crouch+stance,-.075f-.055f*m.Trim+stance);
            var n=h+new Vector3(.15f+.135f*crouch+.138f*lean,(.49f-.08f*crouch)*Torso[Style]+.35f*stance,.145f+stance);
            if(Style==1 && Kai!=null)
            {
                Kai.Pose(m,crouch,lean,Edge,RearEdge,fall,Victory);
                return;
            }
            if(m.Grabbing)
            {
                h=new Vector3(-.08f,.45f,0);
                n=h+new Vector3(m.HeelSide?-.13f:.245f,.17f,m.HeelSide?-.30f:.30f);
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
                var shoulder=n+new Vector3(-.045f,-.085f,s*.137f*size*Shoulders[Style]);
                var elbow=shoulder+new Vector3(i==1?.045f:.21f,-.13f+.17f*s*lean,s*(.26f-.06f*crouch));
                var palm=elbow+new Vector3(.14f,.06f-.18f*crouch+.12f*lean*s,s*(.24f-.07f*crouch));
                if(m.Grabbing && i==(m.HeelSide?0:1))
                {
                    palm=new Vector3(m.HeelSide?-RearEdge:Edge,.044f,m.HeelSide?-.21f:.21f);
                    elbow=(palm+shoulder)*.5f+new Vector3(.16f,.015f,.08f);
                }

                if(Victory>0)
                {
                    float lift=i==0?Salute[Style]:Salute[(Style+3)%6];
                    var axis=new Vector3(.13f,lift-.25f,s*(1.05f-lift*.78f)).normalized;
                    elbow=Vector3.Lerp(elbow,shoulder+axis*.28f,Victory);
                    palm=Vector3.Lerp(palm,elbow+Vector3.Lerp(axis,Vector3.up,lift*.7f)*.27f,Victory);
                }
                if(fall>0)
                {
                    elbow=Vector3.Lerp(elbow,shoulder+new Vector3(.09f,.21f,.23f*s),fall);
                    palm=Vector3.Lerp(palm,elbow+new Vector3(.14f,.24f,.07f*s),fall);
                }
                Bone(sleeve[i],shoulder,elbow);
                Bone(arm[i],elbow,palm);
                hand[i].localPosition=palm;
                hand[i].localRotation=m.Grabbing && i==(m.HeelSide?0:1)?Quaternion.LookRotation(Vector3.down,Vector3.right*s):Quaternion.LookRotation((palm-elbow).normalized,Vector3.up);
            }
            if(Style==0)Maya?.Pose(m,h,n,head,shin,hand,crouch,lean,fall,Victory);
        }
    }
}
