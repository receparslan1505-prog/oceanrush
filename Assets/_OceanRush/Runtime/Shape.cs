using UnityEngine;
using System.Collections.Generic;

namespace OceanRush
{
    // Joined rings share normals around the seam. Colours are stored in linear space.
    internal sealed class Shape
    {
        readonly List<Vector3> points=new();
        readonly List<Color> colors=new();
        readonly List<int> indices=new();
        readonly List<Vector2> uv=new();

        public static Color Tint(string hex)
        {
            ColorUtility.TryParseHtmlString("#"+hex,out var color);
            return QualitySettings.activeColorSpace==ColorSpace.Linear?color.linear:color;
        }
        public void Point(Vector3 p,Color c,Vector2 tex=default)
        {
            points.Add(p);colors.Add(c);uv.Add(tex);
        }
        public void Join(int count,bool reverse=false)
        {
            int start=points.Count-2*count;
            for(int i=0;i<(count==2?1:count);i++)
            {
                int a=start+i,b=start+(i+1)%count;
                if(reverse)(a,b)=(b,a);
                indices.Add(a);indices.Add(a+count);indices.Add(b);
                indices.Add(b);indices.Add(a+count);indices.Add(b+count);
            }
        }
        public void Ring(Vector3 p,float x,float z,Color c,bool join,int count=20)
        {
            for(int j=0;j<count;j++)
            {
                float angle=j*Mathf.PI*2/count;
                Point(p+new Vector3(x*Mathf.Cos(angle),0,z*Mathf.Sin(angle)),c,new Vector2(j/(float)count,p.y));
            }
            if(join)Join(count);
        }
        public void Oval(Vector3 p,Vector3 size,Color c,float tilt=0,int count=12,float yaw=0)
        {
            var q=Quaternion.Euler(0,yaw,tilt);
            for(int i=0;i<=8;i++)
            {
                float lat=Mathf.PI*(i/8f-.5f),r=Mathf.Cos(lat);
                for(int j=0;j<count;j++)
                {
                    float angle=j*Mathf.PI*2/count;
                    Point(p+q*Vector3.Scale(size,new Vector3(r*Mathf.Cos(angle),Mathf.Sin(lat),r*Mathf.Sin(angle))),c);
                }
                if(i!=0)Join(count);
            }
        }
        public Mesh Finish(string name)
        {
            var mesh=new Mesh{name=name};
            mesh.SetVertices(points);mesh.SetColors(colors);mesh.SetUVs(0,uv);
            mesh.SetTriangles(indices,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
            return mesh;
        }
    }

    public sealed partial class SurfRide
    {
        Transform Sculpture(string name,Transform parent,float mode=5)
        {
            var t=Group(name,parent);
            t.gameObject.AddComponent<MeshFilter>();
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Paint(mode==5?"FFEEDD":mode==6?"DEDEDE":mode==7?"AEDE99":mode==8?"AACEEE":mode==9?"BACEEE":mode==10?"CACEEE":mode==11?"DACEEE":"E7FAFE",mode);
            return t;
        }
        Mesh Keep(Shape s,string label)
        {
            var mesh=s.Finish(label);owned.Add(mesh);return mesh;
        }
    }
}
