using System.IO;
using UnityEngine;

namespace OceanRush
{
    // Source axes after conversion: X faces the nose of the character, Z spans the arms.
    internal sealed class KaiRig
    {
        readonly Transform[] joints=new Transform[25];
        readonly Vector3[] origins=new Vector3[25];
        readonly Vector3[] axes=new Vector3[25];
        public readonly GameObject Root;
        public readonly Mesh Skin;
        public readonly Material Fabric;
        const float Scale=.91f;
        public KaiRig(Transform body)
        {
            Root=new GameObject("Kai rig");
            Root.transform.SetParent(body,false);
            var renderer=Root.AddComponent<SkinnedMeshRenderer>();
            var bind=new Matrix4x4[joints.Length];
            void Joint(int i,string label,Vector3 origin,Vector3 axis)
            {
                var t=joints[i]=new GameObject(label).transform;
                t.SetParent(Root.transform,false);
                origins[i]=origin;axes[i]=axis;
                bind[i]=Matrix4x4.Rotate(Quaternion.FromToRotation(axis,Vector3.up))*Matrix4x4.Translate(-origin);
            }
            Joint(0,"Pelvis",new Vector3(-.03f,0,0),Vector3.up);
            Joint(1,"Spine",origins[0],new Vector3(-.018f,.61f,0));
            Joint(2,"Head",new Vector3(-.048f,.61f,0),Vector3.up);
            for(int i=0;i<2;i++)
            {
                int k=3+5*i,s=2*i-1;
                var ankle=new Vector3(-.063f,-.866f,s*.122f);
                var knee=new Vector3(-.029f,-.425f,s*.109f);
                var hip=new Vector3(-.03f,0,s*.094f);
                var shoulder=new Vector3(-.047f,.558f,s*.196f);
                var elbow=new Vector3(-.043f,.535f,s*.445f);
                Joint(k,"Foot "+i,ankle,Vector3.up);
                Joint(k+1,"Calf "+i,ankle,knee-ankle);
                Joint(k+2,"Thigh "+i,knee,hip-knee);
                Joint(k+3,"Upper arm "+i,shoulder,elbow-shoulder);
                Joint(k+4,"Lower arm "+i,elbow,new Vector3(.012f,-.026f,s*.268f));
            }
            for(int i=0;i<2;i++)
            {
                int s=i*2-1,k=13+i*6;
                var wrist=new Vector3(-.064f,.525f,s*.661f);
                Joint(k,"Palm "+i,wrist,Vector3.up);
                for(int digit=0;digit<5;digit++)
                    Joint(k+digit+1,"Finger "+i+"."+digit,
                        new Vector3(digit==4?-.026f:-.104f+.023f*digit,.514f,s*(digit==4?.692f:.748f)),Vector3.up);
            }
            var asset=Resources.Load<TextAsset>("KaiBody");
            using var input=new BinaryReader(new MemoryStream(asset.bytes));
            var points=new Vector3[input.ReadInt32()];
            var indices=new int[input.ReadInt32()];
            var weights=new BoneWeight[points.Length];
            for(int i=0;i<points.Length;i++)
            {
                points[i]=new Vector3(input.ReadSingle(),input.ReadSingle(),input.ReadSingle());
                int a=input.ReadByte(),b=input.ReadByte();
                float t=input.ReadSingle();
                var v=points[i];
                if(Mathf.Abs(v.z)>.626f)
                {
                    int side=v.z>0?1:0,k=13+side*6;
                    int digit=v.x>-.018f?4:Mathf.Clamp(Mathf.RoundToInt((v.x+.104f)/.023f),0,3);
                    float span=Mathf.Abs(v.z);
                    if(span<.683f){a=7+side*5;b=k;t=Mathf.InverseLerp(.626f,.683f,span);}
                    else {a=k;b=k+digit+1;t=Mathf.InverseLerp(digit==4?.685f:.728f,digit==4?.707f:.77f,span);}
                }
                weights[i]=new BoneWeight{boneIndex0=a,boneIndex1=b,weight0=1-t,weight1=t};
            }
            for(int i=0;i<indices.Length;i++)indices[i]=input.ReadUInt16();
            Skin=new Mesh{name="Kai surf skin",vertices=points,triangles=indices,bindposes=bind,boneWeights=weights};
            // Smooth before splitting at UV seams, then copy each source weight exactly.
            Skin.RecalculateNormals();
            var normals=Skin.normals;
            using var map=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("KaiMap").bytes));
            int count=map.ReadInt32();
            var p=new Vector3[count];
            var n=new Vector3[count];
            var uv=new Vector2[count];
            var w=new BoneWeight[count];
            var masks=new Color32[count];
            for(int i=0;i<count;i++)
            {
                int source=map.ReadUInt16();
                var v=points[source];
                bool sleeve=Mathf.Abs(v.z)<.36f && v.y<=.65f;
                bool cloth=v.y>-.36f && (v.y<.12f || sleeve) && !(v.y>.58f && Mathf.Abs(v.z)<.079f);
                bool hair=v.y>.818f || v.y>.657f && v.x<-.092f;
                masks[i]=new Color32((byte)(cloth?255:0),(byte)(hair?255:0),(byte)(v.y>0?255:0),255);
                p[i]=points[source];n[i]=normals[source];w[i]=weights[source];
                uv[i]=new Vector2(map.ReadSingle(),map.ReadSingle());
            }
            for(int i=0;i<indices.Length;i++)indices[i]=map.ReadUInt16();
            Skin.Clear();
            Skin.indexFormat=UnityEngine.Rendering.IndexFormat.UInt16;
            Skin.vertices=p;Skin.colors32=masks;Skin.normals=n;Skin.uv=uv;Skin.triangles=indices;
            Skin.bindposes=bind;Skin.boneWeights=w;
            Fabric=new Material(Resources.Load<Shader>("KaiFabric")){mainTexture=Resources.Load<Texture2D>("KaiMobile")};
            renderer.sharedMesh=Skin;
            renderer.sharedMaterial=Fabric;
            renderer.bones=joints;
            renderer.rootBone=Root.transform;
            renderer.localBounds=new Bounds(Vector3.up*.85f,new Vector3(3,2.8f,3));
        }
        Vector3 pelvis,collar;
        Quaternion torso;
        void Place(int k,Vector3 p,Quaternion q)
        {
            joints[k].SetLocalPositionAndRotation(p,q);
            joints[k].localScale=Vector3.one*Scale;
        }
        void Link(int k,Vector3 start,Vector3 end)
        {
            var aligned=Quaternion.FromToRotation(axes[k],end-start)*Quaternion.FromToRotation(Vector3.up,axes[k]);
            Place(k,start,aligned);
        }

        // Intersection of two spheres in the bend plane. Only the pole controls the bend direction.
        internal static Vector3 Bend(Vector3 a,Vector3 b,Vector3 pole,float upper,float lower)
        {
            Vector3 dir=(b-a).normalized;
            float d=Mathf.Max(.001f,Vector3.Distance(a,b));
            float reach=(upper*upper-lower*lower+d*d)/(2*d);
            var side=Vector3.ProjectOnPlane(pole,dir);
            if(side.sqrMagnitude<1e-6f)side=Vector3.Cross(dir,Mathf.Abs(dir.y)<.9f?Vector3.up:Vector3.right);
            return a+reach*dir+side.normalized*Mathf.Sqrt(Mathf.Max(0,upper*upper-reach*reach));
        }
        public void Pose(SurfMotion motion,float crouch,float lean,float frontEdge,float backEdge,float fall=0,float victory=0)
        {
            float tuck=Mathf.Clamp01(crouch/1.45f);
            int grip=motion.HeelSide?-1:1;
            Fabric.SetFloat("_Wet",Mathf.Clamp01(.24f+motion.Speed*.024f+motion.Skills.Spray+motion.Jet*.25f));
            Fabric.SetFloat("_Breeze",motion.Speed*.028f+motion.CrossSpeed*.08f);
            pelvis=new Vector3(-.069f-.109f*tuck+.045f*lean,.852f-.32f*tuck,-.024f-.034f*motion.Trim);
            var direction=new Vector3(.21f+.67f*tuck+.14f*lean,1-.33f*tuck,.16f+.14f*tuck).normalized;
            if(motion.Grabbing)
            {
                pelvis=new Vector3(-.112f,.428f,0);
                direction=new Vector3(grip>0?.46f:-.2f,.33f,grip*.94f).normalized;
            }
            torso=Quaternion.FromToRotation(axes[1],direction);
            collar=pelvis+direction*(Scale*axes[1].magnitude);
            Place(0,pelvis,Quaternion.identity);
            Link(1,pelvis,collar);
            Place(2,collar,Quaternion.Euler(0,-54-9*motion.Steering,-8-9*tuck));
            for(int i=0;i<2;i++)
            {
                int s=2*i-1,k=3+i*5;
                // Keep the sole on the flat part of the deck with the front toes turned out.
                var ankle=new Vector3(-.046f,.1417f,s*.345f);
                var hip=pelvis+Vector3.forward*(s*.094f*Scale);
                var pole=new Vector3(1,0,i==1?.65f:-.21f);
                var knee=Bend(hip,ankle,pole,axes[k+2].magnitude*Scale,axes[k+1].magnitude*Scale);
                Place(k,ankle,Quaternion.Euler(0,i==1?-34:11,0));
                Link(k+1,ankle,knee);
                Link(k+2,knee,hip);

                Vector3 shoulder=pelvis+torso*((origins[k+3]-origins[0])*Scale);
                bool grab=motion.Grabbing && i==(motion.HeelSide?0:1);
                float upper=axes[k+3].magnitude*Scale,lower=axes[k+4].magnitude*Scale;
                var target=grab ? new Vector3(motion.HeelSide?-backEdge:frontEdge,.055f,s*.21f)
                    : shoulder+new Vector3(i==1?.133f:.216f,-.149f-.195f*tuck+s*.143f*lean,s*(.39f-.113f*tuck));
                if(motion.Grabbing && !grab)target=shoulder+new Vector3(.18f,.18f,.37f*s);
                if(victory>0)target=Vector3.Lerp(target,shoulder+new Vector3(.14f,.43f,.18f*s),victory);
                if(fall>0)target=Vector3.Lerp(target,shoulder+new Vector3(.16f,.32f,.25f*s),fall);
                var toward=(target-shoulder).normalized;
                var wrist=grab?target+new Vector3(s*.006f,.116f,0):
                    shoulder+toward*Mathf.Clamp((target-shoulder).magnitude,.13f,upper+lower-.009f);
                var elbow=Bend(shoulder,wrist,grab?new Vector3(.7f*s,.4f,s):new Vector3(-.65f,-1,s*.25f),upper,lower);
                Link(k+3,shoulder,elbow);
                Link(k+4,elbow,wrist);
                int palm=13+i*6;
                var fingerDir=grab?Vector3.down:((wrist-elbow).normalized+.17f*Vector3.down).normalized;
                var palmRotation=Quaternion.LookRotation(s*fingerDir,grab?s*Vector3.right:Vector3.up);
                Place(palm,wrist,palmRotation);
                for(int digit=0;digit<5;digit++)
                {
                    int joint=palm+1+digit;
                    var basePoint=wrist+palmRotation*((origins[joint]-origins[palm])*Scale);
                    float curl=grab?(digit==4?-24:42+digit*4):8+digit*3;
                    Place(joint,basePoint,palmRotation*Quaternion.Euler(s*curl,0,0));
                }
            }
        }
    }
}
