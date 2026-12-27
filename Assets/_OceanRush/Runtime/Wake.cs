using UnityEngine;

namespace OceanRush
{
    public sealed partial class SurfRide
    {
        const int ParticleCount=88;
        readonly Vector3[] sprayVertices=new Vector3[ParticleCount*3], sprayPositions=new Vector3[ParticleCount], sprayVelocity=new Vector3[ParticleCount];
        readonly float[] sprayAge=new float[ParticleCount];
        Mesh foamSpray;
        Transform sprayRoot;
        float remainder;
        int nextDrop;
        void BuildWake()
        {
            sprayRoot=Group("Rail spray",transform);
            foamSpray=new Mesh{name="Spray fan"};
            owned.Add(foamSpray);foamSpray.MarkDynamic();
            foamSpray.vertices=sprayVertices;
            int[] indices=new int[sprayVertices.Length];
            for(int i=0;i<indices.Length;i++)indices[i]=i;
            foamSpray.triangles=indices;
            sprayRoot.gameObject.AddComponent<MeshFilter>().sharedMesh=foamSpray;
            sprayRoot.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Paint("DCF9FF");
        }
        void WakeStep(float dt,bool touchdown)
        {
            water.SetFloat("_WakeSpeed",motion.Speed);
            if(lobby || dt==0 || motion.Landing.Fallen)
            {
                sprayRoot.gameObject.SetActive(false);
                System.Array.Clear(sprayAge,0,ParticleCount);
                System.Array.Clear(sprayVertices,0,sprayVertices.Length);
                remainder=0;
                return;
            }
            if(!sprayRoot.gameObject.activeSelf)sprayRoot.gameObject.SetActive(true);
            float lean=Mathf.Clamp(motion.Steering+motion.Skills.Carve,-1,1);
            if(!motion.Flying) remainder+=(profile.eco?.48f:1)*(dt*motion.Speed*(3+7*Mathf.Abs(lean)+10*motion.Skills.Spray)+(touchdown?motion.Touchdown*4:0));
            while(remainder>=1)
            {
                remainder--;
                int k=nextDrop++%ParticleCount;
                float side=!touchdown && Mathf.Abs(lean)>.25f?-Mathf.Sign(lean):(k%2==0?1:-1);
                float kick=touchdown?Mathf.Clamp(motion.Touchdown*.34f,1,4):Mathf.Abs(lean)*2+motion.Skills.Spray*2;
                sprayAge[k]=.38f;
                sprayPositions[k]=Deck.TransformPoint(side*.26f,.04f,-.36f-k%9*.055f);
                sprayVelocity[k]=new Vector3(side*(1.12f+kick+k%7*.19f),.86f+kick+k%5*.24f,motion.Speed*.39f-k%3);
            }
            for(int i=0;i<ParticleCount;i++)
            {
                if(sprayAge[i]<=0)continue;
                sprayAge[i]-=dt;
                sprayVelocity[i].y-=14*dt;
                var p=sprayPositions[i]+=sprayVelocity[i]*dt;
                float size=(.008f+i%5*.003f)*Mathf.Max(0,sprayAge[i])/.38f;
                var right=view.transform.right*size;
                sprayVertices[i*3]=p-right;
                sprayVertices[i*3+1]=p+right;
                sprayVertices[i*3+2]=p+sprayVelocity[i].normalized*(size*3)+Vector3.up*size;
            }
            foamSpray.vertices=sprayVertices;
            foamSpray.RecalculateNormals();
            foamSpray.bounds=new Bounds(Deck.position,new Vector3(30,30,30));
        }
    }
}
