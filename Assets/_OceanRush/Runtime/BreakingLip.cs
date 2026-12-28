using UnityEngine;

namespace OceanRush
{
    public sealed partial class SurfRide
    {
        const int LipRows=83,LipCols=8;
        readonly Vector3[] lipPoints=new Vector3[LipRows*LipCols];
        Mesh lipMesh;
        Transform lipRoot;
        void BuildLip()
        {
            lipRoot=Group("Spilling crest",transform);
            lipMesh=new Mesh{name="Spilling crest"};
            owned.Add(lipMesh);
            lipMesh.MarkDynamic();
            lipMesh.vertices=lipPoints;
            lipMesh.triangles=LipIndices();
            lipRoot.gameObject.AddComponent<MeshFilter>().sharedMesh=lipMesh;
            lipRoot.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Paint("D7FAFE",4.25f);
            lipRoot.gameObject.SetActive(false);
        }
        static int[] LipIndices()
        {
            var faces=new int[(LipRows-1)*(LipCols-1)*6];
            int i=0;
            for(int a=0;a<LipRows-1;a++)
            for(int b=0;b<LipCols-1;b++)
            {
                int k=a*LipCols+b;
                faces[i++]=k;faces[i++]=k+LipCols;faces[i++]=k+1;
                faces[i++]=k+1;faces[i++]=k+LipCols;faces[i++]=k+LipCols+1;
            }
            return faces;
        }
        void MoveLip(float z,float t)
        {
            for(int i=0;i<LipRows;i++)
            {
                float at=Mathf.Floor(z)-13+i;
                var row=new BreakRow(at,t,motion.Profile);
                float strength=row.Breaking*(motion.Barrels?1-TubeBlend(at):1);
                float top=row.Height(row.Side*row.Bank);
                for(int j=0;j<LipCols;j++)
                {
                    float u=j/(LipCols-1f);
                    float reach=u*(.23f+strength*1.8f)+.17f*Mathf.Sin(3.14f*u);
                    float drop=strength*(u*u*1.65f-.65f*Mathf.Sin(u*3.14f));
                    float y=top+.045f-drop+.085f*u*Mathf.Sin(at*3-t*6)-.24f*(1-u)*(1-u);
                    lipPoints[i*LipCols+j]=new Vector3(row.Side*(row.Bank+reach-.23f),y,at);
                }
            }
            lipMesh.vertices=lipPoints;
            lipMesh.RecalculateNormals();
            lipMesh.RecalculateBounds();
        }
    }
}