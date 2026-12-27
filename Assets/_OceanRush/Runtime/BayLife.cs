using UnityEngine;
using System.Collections.Generic;

namespace OceanRush
{
    public sealed partial class SurfRide
    {
        readonly Transform[] stars=new Transform[12],fish=new Transform[8],fins=new Transform[2];
        readonly Vector3[] shoal=new Vector3[8];
        readonly Transform[] islands=new Transform[4];

        Transform Group(string label,Transform parent)
        {
            var t=new GameObject(label).transform;
            t.SetParent(parent,false);
            return t;
        }
        void BuildBay()
        {
            var mesh=new Mesh { name="Faceted star" };
            owned.Add(mesh);
            var verts=new List<Vector3>();
            var tris=new List<int>();
            Vector3 Point(int i)
            {
                float a=i*Mathf.PI*.2f;
                return new Vector3(Mathf.Sin(a),Mathf.Cos(a),0)*(i%2==0?.48f:.23f);
            }
            for(int i=0;i<10;i++)
            for(int s=-1;s<=1;s+=2)
            {
                int k=verts.Count;
                verts.Add(Vector3.forward*(.145f*s)); verts.Add(Point(i)); verts.Add(Point(i+s));
                tris.Add(k); tris.Add(k+2); tris.Add(k+1);
            }
            mesh.SetVertices(verts);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();
            for(int i=0;i<stars.Length;i++)
            {
                var t=stars[i]=Group(i%2==0?"Gold star":"Coral star",transform);
                t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
                t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Paint(i%2==0?"FFCA18":"FF4972");
            }
            for(int i=0;i<fish.Length;i++)
                fish[i]=AnimalMesh("Reef fish",Swimmer(3,i%2==0?"FF8B16":"23B9B8"),10,.26f+i%3*.045f);
            for(int i=0;i<2;i++)fins[i]=AnimalMesh("Spinner dolphin",Swimmer(1,"257C93"),9,1.1f);
            shark=AnimalMesh("Reef shark",Swimmer(0,"364D5D"),8,1.58f);
            for(int i=0;i<islands.Length;i++)
            {
                var t=islands[i]=Group("Island "+i,transform);
                BuildCoast(i,t);
                for(int k=-3;k<=3;k++)
                {
                    var branch=Part("Coral",t,new Vector3(k*1.08f,terrain[i].w*.74f,k*1.4f),new Vector3(.82f,2.3f+.7f*Mathf.Cos(k*4),.84f),
                        k%2==0?"FF555B":"DE81FF",PrimitiveType.Capsule);
                    branch.gameObject.SetActive(false);
                    branch.localRotation=Quaternion.Euler(k*8,0,k*18);
                }

                for(int j=-1;j<=1;j++)
                {
                    float angle=j<0?4.3f:1.1f;
                    float u=j==0?1:.58f;
                    float height=2.45f+.54f*Mathf.Sin(i*7+j*5);
                    var basePoint=CoastPoint(i,angle,(1-4.6f*terrain[i].z)*(1-u),Peak(i,angle,u));
                    PalmTree(t,basePoint,i*3+j+1,height);
                }
            }
        }

        void MoveBay(float dt)
        {
            float z=motion.Distance,x=motion.Lateral,t=(float)motion.Time;
            for(int i=0;i<islands.Length;i++)
            {
                MoveCoast(i,z,t);
            }
            water.SetVectorArray("_Coast",shores);
            SwimShark(x,z,t);
            int first=Mathf.Max(1,Mathf.CeilToInt((z-2)/BayRoute.Gap));
            for(int i=0;i<stars.Length;i++)
            {
                int id=first+i/2;
                Transform star=stars[i];
                bool visible=!route.Taken(id) && !testingLegacy && (!profile.eco || i<6);
                if(star.gameObject.activeSelf!=visible) star.gameObject.SetActive(visible);
                if(!visible) continue;
                float px=route.X(id,i%2!=0),pz=id*BayRoute.Gap;
                star.position=new Vector3(px,Swell.Surface(px,pz,t,motion.Profile)+1.05f+.14f*Mathf.Sin(t*3+i),pz);
                star.rotation=Quaternion.Euler(0,154+36*Mathf.Sin(t*3+id),9*Mathf.Cos(id+t*2));
            }
            for(int i=0;i<fish.Length;i++)
            {
                bool enabledFish=!profile.eco || i<4;
                if(fish[i].gameObject.activeSelf!=enabledFish) fish[i].gameObject.SetActive(enabledFish);
                if(!enabledFish) continue;
                Vector3 p=shoal[i];
                if(dt==0 || p.z<z-4) p=new Vector3(x+(i%2==0?1:-1)*(1.2f+i*.38f),0,z+6+i*2.1f);
                float away=Mathf.Clamp01(1-new Vector2(p.x-x,p.z-z).magnitude/6);
                float dx=away*6*Mathf.Sign(p.x-x)+Mathf.Sin(t*2+i);
                p.x=Mathf.Clamp(p.x+dx*dt,-13,13); p.z+=2*dt;
                shoal[i]=p;
                float a=t*4+i*1.9f;
                p.y=Swell.Surface(p.x,p.z,t,motion.Profile)+.62f*Mathf.Sin(a)-.18f;
                fish[i].SetPositionAndRotation(p,Quaternion.Euler(-42*Mathf.Cos(a),Mathf.Atan2(dx,2)*Mathf.Rad2Deg,0));
            }
            for(int i=0;i<2;i++)
            {
                var d=fins[i];
                bool show=motion.Landing.Combo>=(i==0?10:15);
                if(d.gameObject.activeSelf!=show) d.gameObject.SetActive(show);
                if(!show) continue;
                float a=t*2.7f+i*.42f,px=x+(i==0?-3.4f:3.7f),pz=z+2+i;
                float y=Swell.Surface(px,pz,t,motion.Profile)+2.1f*Mathf.Sin(a);
                d.SetPositionAndRotation(new Vector3(px,y,pz),Quaternion.Euler(-55*Mathf.Cos(a),0,0));
            }
        }
    }
}
