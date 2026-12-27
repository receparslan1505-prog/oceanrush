using System.IO;
using UnityEngine;

namespace OceanRush
{
    // Source axes after conversion: X faces the nose of the character, Z spans the arms.
    internal sealed class KaiRig
    {
        readonly Transform[] joints=new Transform[13];
        readonly Vector3[] origins=new Vector3[13];
        readonly Vector3[] axes=new Vector3[13];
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
                weights[i]=new BoneWeight{boneIndex0=a,boneIndex1=b,weight0=1-t,weight1=t};
            }
            for(int i=0;i<indices.Length;i++)indices[i]=input.ReadUInt16();
            Skin=new Mesh{name="Kai surf skin",vertices=points,triangles=indices,bindposes=bind,boneWeights=weights};
            // Smooth before splitting at UV seams, then copy each source weight exactly.
            Skin.RecalculateNormals();
            var normals=Skin.normals;
            using var map=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("KaiUV").bytes));
            int count=map.ReadInt32();
            var p=new Vector3[count];
            var n=new Vector3[count];
            var uv=new Vector2[count];
            var w=new BoneWeight[count];
            for(int i=0;i<count;i++)
            {
                int source=map.ReadUInt16();
                p[i]=points[source];n[i]=normals[source];w[i]=weights[source];
                uv[i]=new Vector2(map.ReadSingle(),map.ReadSingle());
            }
            for(int i=0;i<indices.Length;i++)indices[i]=map.ReadInt32();
            Skin.Clear();
            Skin.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            Skin.vertices=p;Skin.normals=n;Skin.uv=uv;Skin.triangles=indices;
            Skin.bindposes=bind;Skin.boneWeights=w;
            Fabric=new Material(Resources.Load<Shader>("KaiFabric")){mainTexture=Resources.Load<Texture2D>("KaiAlbedo")};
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
        public void Pose(SurfMotion motion,float crouch,float lean,float frontEdge,float backEdge)
        {
            float tuck=Mathf.Clamp01(crouch/1.45f);
            pelvis=new Vector3(-.069f-.109f*tuck+.045f*lean,.852f-.32f*tuck,-.024f-.034f*motion.Trim);
            var direction=new Vector3(.21f+.67f*tuck+.14f*lean,1-.33f*tuck,.16f+.14f*tuck).normalized;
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
                var toward=(target-shoulder).normalized;
                var wrist=shoulder+toward*Mathf.Clamp((target-shoulder).magnitude-(grab?.105f:0),.13f,upper+lower-.009f);
                var elbow=Bend(shoulder,wrist,new Vector3(-.65f,-1,s*.25f),upper,lower);
                Link(k+3,shoulder,elbow);
                Link(k+4,elbow,wrist);
            }
        }
    }
}
