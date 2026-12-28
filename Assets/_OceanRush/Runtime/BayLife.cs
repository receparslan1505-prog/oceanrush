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
            BuildLife();
            for(int i=0;i<islands.Length;i++)
            {
                var t=islands[i]=Group("Island "+i,transform);
                BuildCoast(i,t);
                for(int k=-3;k<=3;k++)CoralFan(t,i,k);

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
            PositionShoals(motion.Distance);
            float z=motion.Distance,x=motion.Lateral,t=(float)motion.Time;
            for(int i=0;i<islands.Length;i++)
            {
                MoveCoast(i,z,t);
            }
            water.SetVectorArray("_Coast",shores);
            Tide();
            Navigation(z,t);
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
            LifeStep(dt,x,z,t);
        }
    }
}
