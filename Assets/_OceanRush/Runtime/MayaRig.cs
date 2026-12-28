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

        public void Pose(SurfMotion m,Vector3 pelvis,Vector3 collar,Transform head,Transform[] shin,
            Transform[] hands,float crouch,float lean,float fall,float victory)
        {
            var hips=Quaternion.Euler(0,-6-5*lean,0);
            var spine=Quaternion.FromToRotation(Vector3.up,collar-pelvis)*Quaternion.Euler(0,-15-8*lean,0);
            Place(0,pelvis,hips);
            Place(1,pelvis,spine);
            var neck=pelvis+spine*bind[2];
            var gaze=head.localRotation*Quaternion.Euler(3*lean,0,6+3*crouch);
            var skull=head.localPosition-gaze*(Vector3.up*.07f);
            Place(2,neck,Quaternion.FromToRotation(Vector3.up,skull-neck));
            Place(3,skull,gaze);
            for(int i=0;i<2;i++)
            {
                int k=4+7*i,s=2*i-1;
                var hip=pelvis+hips*bind[k];
                var foot=feet[i];
                var ankle=foot.localPosition+foot.localRotation*new Vector3(-.065f,.042f,0);
                var kneeGuide=shin[i].localPosition+shin[i].localRotation*(Vector3.up*shin[i].localScale.y);
                var pole=kneeGuide-(hip+ankle)*.5f;
                // Open the leading knee to clear the ribcage in the toe-side tuck.
                if(i==1 && m.Grabbing && !m.HeelSide)pole=new Vector3(.1f,0,.65f);
                var knee=KaiRig.Bend(hip,ankle,pole,.38f,.38f);
                Place(k,hip,Quaternion.FromToRotation(Vector3.down,knee-hip));
                Place(k+1,knee,Quaternion.FromToRotation(Vector3.down,ankle-knee));
                Place(k+2,ankle,foot.localRotation);

                // Keep the back hand low and the leading elbow soft. Blend out
                // the offset during salutes and falls. A grab pins the fingertips.
                bool grab=m.Grabbing && i==(m.HeelSide?0:1);
                var shoulder=pelvis+spine*bind[k+3];
                var target=hands[i].localPosition;
                var relax=i==0?new Vector3(-.18f,-.25f,.14f):new Vector3(-.06f,-.045f,-.115f);
                target+=relax*(1-Mathf.Max(victory,fall))*(1-.35f*crouch);
                if(m.Grabbing && !grab)target=shoulder+new Vector3(.07f,.19f,.42f*s);
                if(grab)target=hands[i].localPosition+Vector3.up*.146f+Vector3.forward*(.032f*s);
                var wrist=shoulder+Vector3.ClampMagnitude(target-shoulder,.514f);
                var elbow=KaiRig.Bend(shoulder,wrist,grab?new Vector3(.62f*s,0,s):
                    new Vector3(-.53f,-1,.35f*s),.26f,.26f);
                var axis=Vector3.forward*s;
                Place(k+3,shoulder,Quaternion.FromToRotation(axis,elbow-shoulder));
                Place(k+4,elbow,Quaternion.FromToRotation(axis,wrist-elbow));
                var direction=grab?Vector3.down:((wrist-elbow).normalized+Vector3.down*.28f).normalized;
                var palm=Quaternion.FromToRotation(axis,direction)*Quaternion.Euler(0,0,grab?0:-17);
                Place(k+5,wrist,palm);
                Place(k+6,wrist+palm*(bind[k+6]-bind[k+5]),palm*Quaternion.Euler(grab?s*28:0,0,0));
            }
        }
    }
}
