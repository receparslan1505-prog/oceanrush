using UnityEngine;

namespace OceanRush
{
    public sealed partial class SurfRide
    {
        readonly Vector4[] runup=new Vector4[4];
        readonly float[,] lastHeight=new float[4,12],hitTime=new float[4,12],powerAtHit=new float[4,12];
        readonly Vector3[,] hitPoint=new Vector3[4,12];
        Transform cascade;
        void MakeFalls(Transform root)
        {
            cascade=Group("Waterfall",root);
            var s=new Shape();
            for(int row=0;row<=18;row++)
            {
                float f=row/18f;
                float h=Mathf.Lerp(-3.9f,10.1f,f);
                for(int j=0;j<16;j++)
                {
                    float u=(j%8)/7f;
                    if(j>=8)u=1-u;
                    var p=CoastPoint(1,Mathf.PI+(u-.5f)*.35f*(1.55f-.55f*f),1.17f-.024f*h-.25f*Mathf.Pow(f,6), h);
                    p.x+=.15f*Mathf.Sin(j*4.36f+f*3)+(j>=8?.22f:0);
                    s.Point(p,Color.white,new Vector2(u,f));
                }
                if(row>0)s.Join(16);
            }
            cascade.gameObject.AddComponent<MeshFilter>().sharedMesh=Keep(s,"Plunge");
            cascade.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Paint("BEFAFD",13);
        }

        void Tide()
        {
            float t=(float)motion.Time;
            for(int i=0;i<4;i++)
            {
                
                float h(float u)
                {
                    var p=islands[i].position+CoastPoint(i,(i%2==0?0:Mathf.PI)+u,1,0);
                    return Swell.Surface(p.x,p.z,t,motion.Profile);
                }
                float side=i%2==0?1:-1;
                runup[i]=new Vector4(h(-side*1.35f),h(0),h(side*1.35f),0);
            }
            Shader.SetGlobalVectorArray("_ShoreWave",runup);
            coastRenderer[0].GetComponent<MeshRenderer>().sharedMaterial.SetVectorArray("_Coast",shores);
            var plunge=cascade.position+CoastPoint(1,Mathf.PI,1.17f,0);
            Shader.SetGlobalVector("_Falls",new Vector4(plunge.x,plunge.z,6*motion.Profile.Side,1));
        }

        void CoralFan(Transform parent,int id,int k)
        {
            var fan=new Shape();
            var tint=Shape.Tint(k%2==0?"E35F52":"B968B3");
            void Branch(Vector3 a,float angle,float length,int level)
            {
                var end=a+new Vector3(Mathf.Sin(angle),Mathf.Cos(angle),.21f*Mathf.Sin(17*angle+k))*length;
                for(int j=0;j<=4;j++)
                {
                    float f=j*.25f,r=(.038f+.018f*level)*(1-.42f*f);
                    fan.Ring(Vector3.Lerp(a,end,f),r,r,Color.Lerp(tint,Shape.Tint("FFC490"),f/(level+1)),j!=0,6);
                }
                if(level==0)return;
                Branch(end,angle*.68f+.59f,length*.72f,level-1);
                Branch(end,angle*.63f-.48f,length*.83f,level-1);
            }
            Branch(Vector3.zero,k*.15f,.86f,3);
            var c=Sculpture("Coral",parent);
            c.GetComponent<MeshFilter>().sharedMesh=Keep(fan,"Staghorn");
            c.localPosition=CoastPoint(id,(id%2==0?0:Mathf.PI)+k*.22f,1.04f,-1.34f);
            c.localRotation=Quaternion.Euler(0,82+k*13,0);
            c.gameObject.SetActive(false);
        }

        static void Plant(Shape mesh,Vector3 at,float size,float seed,Color tip)
        {
            for(int leaf=0;leaf<9;leaf++)
            {
                float a=seed+leaf*2.4f;
                var forward=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                var across=Vector3.Cross(Vector3.up,forward);
                for(int row=0;row<=4;row++)
                {
                    float f=row*.25f;
                    float height=f*(2.5f+.41f*Mathf.Sin(leaf))-1.55f*f*f;
                    var c=at+size*(forward*f*(.8f+.29f*(leaf%3))+Vector3.up*(height-.34f));
                    float w=size*.19f*Mathf.Sin(f*Mathf.PI);
                    var color=Color.Lerp(Shape.Tint("0B432C"),tip,f);
                    mesh.Point(c-across*w,color);
                    mesh.Point(c+across*w,color);
                    if(row>0)mesh.Join(2);
                }
            }
        }
    }
}