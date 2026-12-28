using UnityEngine;

namespace OceanRush
{
    public sealed partial class SurfRide
    {
        readonly Transform[] stars=new Transform[12],fish=new Transform[8],fins=new Transform[2];
        readonly MeshRenderer[] starShade=new MeshRenderer[12];
        readonly bool[] starFar=new bool[12];
        readonly Material[] starPaint=new Material[4];
        Material StarPaint(bool gold,bool far)=>starPaint[(gold?0:2)+(far?1:0)];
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
            var gold=CollectibleMark.BuildGold();
            var risk=CollectibleMark.BuildRisk();
            owned.Add(gold);owned.Add(risk);
            starPaint[0]=Paint(CollectibleMark.GoldNear);starPaint[1]=Paint(CollectibleMark.GoldFar);
            starPaint[2]=Paint(CollectibleMark.RiskNear);starPaint[3]=Paint(CollectibleMark.RiskFar);
            for(int i=0;i<stars.Length;i++)
            {
                bool prize=CollectibleMark.Gold(i);
                var t=stars[i]=Group(prize?"Gold star":"Coral star",transform);
                t.gameObject.AddComponent<MeshFilter>().sharedMesh=prize?gold:risk;
                starShade[i]=t.gameObject.AddComponent<MeshRenderer>();
                starFar[i]=false;
                starShade[i].sharedMaterial=StarPaint(prize,false);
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
                bool prize=CollectibleMark.Gold(i);
                float dist=new Vector2(px-x,pz-z).magnitude;
                star.localScale=Vector3.one*CollectibleMark.Scale(prize,dist);
                bool far=CollectibleMark.Far(dist);
                if(starFar[i]!=far)
                {
                    starFar[i]=far;
                    starShade[i].sharedMaterial=StarPaint(prize,far);
                }
            }
            LifeStep(dt,x,z,t);
        }
    }
}
