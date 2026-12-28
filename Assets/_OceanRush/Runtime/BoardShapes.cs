using UnityEngine;

namespace OceanRush
{
    public sealed partial class SurfRide
    {
        // Length, beam, nose taper, tail ratio, swallow depth, rocker and fin count.
        static readonly (float length,float width,float nose,float tail,float cut,float lift,int fins)[] outlines={
            (2.36f,.67f,.68f,.38f,0,.14f,3), (2.84f,.76f,.36f,.54f,0,.09f,1),
            (1.94f,.72f,.58f,.76f,.17f,.10f,2), (2.60f,.66f,.82f,.07f,0,.19f,1),
            (2.06f,.61f,.94f,.45f,0,.16f,3), (2.20f,.72f,.39f,.77f,.045f,.07f,4),
            (2.74f,.71f,.47f,.12f,0,.12f,3), (1.86f,.69f,.32f,.64f,0,.085f,2),
            (2.48f,.63f,.98f,.53f,.09f,.21f,4), (2.13f,.76f,.49f,.84f,.22f,.085f,2),
            (2.93f,.79f,.26f,.32f,0,.06f,1), (2.58f,.59f,1.08f,.17f,.04f,.24f,3)
        };
        // Depth, rake, chord and outward cant, indexed by the equipped hull.
        static readonly Vector4[] blades={
            new(.145f,.096f,.093f,.026f),new(.252f,.16f,.114f,0),new(.156f,.065f,.138f,.019f),
            new(.225f,.19f,.085f,0),new(.134f,.132f,.074f,.034f),new(.124f,.059f,.086f,.023f),
            new(.171f,.15f,.104f,.018f),new(.158f,.098f,.127f,.04f),new(.13f,.122f,.08f,.032f),
            new(.152f,.042f,.15f,.016f),new(.263f,.106f,.122f,0),new(.168f,.121f,.09f,.013f)};
        readonly Mesh[] boards=new Mesh[12];
        Transform boardHull;
        int displayedBoard=-1;
        void FitBoard(int id)
        {
            if(displayedBoard==id)return;
            displayedBoard=id;
            var spec=outlines[id];
            float k=.42f/spec.length;
            rider.RearEdge=.5f*spec.width*Mathf.Lerp(1,spec.tail,Mathf.Pow(k,2.3f));
            rider.Edge=.5f*spec.width*Mathf.Pow(1-k*k,spec.nose);
            if(!boards[id])boards[id]=MakeBoard(id);
            boardHull.GetComponent<MeshFilter>().sharedMesh=boards[id];
        }
        Mesh MakeBoard(int id)
        {
            var spec=outlines[id];
            var s=new Shape();
            var baseColor=Shape.Tint(Boards[id]);
            var rail=Shape.Tint(Catalog.Rails[id]);
            var ink=Shape.Tint("102842");
            var pearl=Shape.Tint("FFF9E5");
            const int steps=84,around=64;
            for(int i=0;i<=steps;i++)
            {
                float f=i/(float)steps,k=f*2-1;
                float breadth=Mathf.Pow(Mathf.Max(0,1-k*k),spec.nose);
                if(k<0)breadth=Mathf.Lerp(1,spec.tail,Mathf.Pow(-k,2.3f));
                // Preserve the standing area and measured grab rails.
                float shoulder=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.29f,.78f,Mathf.Abs(k)));
                breadth*=1+shoulder*Mathf.Sin(Mathf.PI*Mathf.Abs(k))*(id%3-1)*.105f;
                float z=k*spec.length*.5f;
                float curve=spec.lift*Mathf.Pow(Mathf.Max(0,k-.49f)/.51f,2.3f)
                    +.044f*Mathf.Pow(Mathf.Max(0,-k-.56f)/.44f,2);
                for(int j=0;j<around;j++)
                {
                    float a=2*Mathf.PI*j/around,u=Mathf.Cos(a),v=Mathf.Sin(a);
                    float x=u*spec.width*.5f*breadth;
                    float notch=spec.cut*(1-Mathf.Abs(u))*Mathf.Pow(1-f,14);
                    float y=curve+.018f+.05f*Mathf.Sign(v)*Mathf.Pow(Mathf.Abs(v),.37f);
                    var color=baseColor;
                    float stripe=id%4==1?Mathf.Abs(u-.45f*Mathf.Sin(9*f)):Mathf.Abs(u);
                    if(id%4==0 && stripe<.135f)color=rail;
                    if(id%4==1 && stripe<.23f)color=pearl;
                    if(id%4==2 && Mathf.Repeat(f*4+u*.50f,1)<.40f)color=rail;
                    if(id%4==3 && Mathf.Repeat(f*5+.62f*stripe,1)<.28f)color=pearl;
                    if(id==3 || id==10) color=Color.Lerp(color,Shape.Tint("C68246"),.25f+.1f*Mathf.Sin(58*u+f));
                    if(Mathf.Abs(u)<.032f)color=ink;
                    if(f<.25f && f>.045f && Mathf.Abs(u)<.75f && id%3!=1)
                        color=Color.Lerp(ink,rail,.08f+.12f*(i%2));
                    if(Mathf.Abs(u)>.92f || i==0 || i==steps)color=rail;
                    s.Point(new Vector3(x,y,z+notch),color,new Vector2(u,f));
                }
                if(i>0)s.Join(around,true);
            }
            // Seal the tail with a narrow fan at each deck-to-bottom cross section.
            for(int j=0;j<=around/2;j++)
            {
                float a=Mathf.PI*j/(around/2),u=Mathf.Cos(a);
                float x=u*spec.width*.5f*spec.tail,z=-spec.length*.5f+spec.cut*(1-Mathf.Abs(u));
                float y=.05f*Mathf.Pow(Mathf.Abs(Mathf.Sin(a)),.37f);
                s.Point(new Vector3(x,.062f-y,z),rail);s.Point(new Vector3(x,.062f+y,z),rail);
                if(j>0)s.Join(2);
            }
            for(int j=0;j<spec.fins;j++)
            {
                bool mid=spec.fins%2==1 && j==0;
                float side=mid?0:j%2==0?1:-1;
                var blade=blades[id];
                float reach=blade.x*(mid && spec.fins>1?1.13f:spec.fins==4 && j<2?.82f:1);
                float z=-spec.length*.5f+(mid?.21f:j>=2 && spec.fins==4?.49f:.32f);
                for(int r=0;r<=7;r++)
                {
                    float t=r/7f;
                    float chord=blade.z*(1-Mathf.Pow(t,1.25f+.43f*(id%5)));
                    float offset=side*(Mathf.Min(.14f,spec.width*spec.tail*.32f+.041f)+blade.w*t);
                    s.Ring(new Vector3(offset,.022f-reach*t,z-blade.y*t*t),.014f*(1-t),chord,r<5?ink:rail,r>0,10);
                }
            }
            return Keep(s,Catalog.Names[1][id]);
        }
    }
}
