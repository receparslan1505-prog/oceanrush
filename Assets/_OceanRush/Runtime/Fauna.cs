using UnityEngine;

namespace OceanRush
{
    public sealed partial class SurfRide
    {
        Transform shark;
        Transform AnimalMesh(string label,Shape body,int mode,float scale)
        {
            var t=Sculpture(label,transform,mode);
            var model=Keep(body,label);
            var b=model.bounds;b.Expand(.65f);model.bounds=b;
            t.GetComponent<MeshFilter>().sharedMesh=model;
            t.localScale=Vector3.one*scale;
            return t;
        }

        // Longitudinal body sections, countershading and species-specific fins.
        static Shape Swimmer(int kind,string back)
        {
            bool shark=kind==0,dolphin=kind==1,whale=kind==2,fish=kind==3;
            var s=new Shape();
            var dark=Shape.Tint(back);var light=Shape.Tint("DFEFE8");var eye=Shape.Tint("101B28");
            float beam=whale?.34f:fish?.145f:.245f;
            for(int i=0;i<=32;i++)
            {
                float f=i/32f,z=f*2-1;
                float width=Mathf.Pow(Mathf.Max(0,1-z*z),whale?.40f:.62f)*(.91f+.28f*z)*Mathf.Lerp(.37f,1,Mathf.SmoothStep(0,1,f*2));
                for(int j=0;j<20;j++)
                {
                    float angle=j*Mathf.PI/10;
                    float y=Mathf.Sin(angle);
                    var c=Color.Lerp(light,dark,Mathf.SmoothStep(0,1,(y+.42f)*2.4f));
                    if(fish && (i==8||i==15||i==22))c=light;
                    s.Point(new Vector3(beam*width*Mathf.Cos(angle),width*y*(fish?.29f:beam),z),c);
                }
                if(i>0)s.Join(20,true);
            }
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*beam;
                s.Oval(new Vector3(x*.81f,.018f,.65f),new Vector3(.026f,.03f,.036f),eye);
                s.Oval(new Vector3(x*.85f,.031f,.662f),Vector3.one*.012f,Color.white,0,8);
                if(!fish)
                    s.Oval(new Vector3(x*1.19f,-.11f,.14f),new Vector3(whale?.42f:.26f,.033f,.111f),dark,-24*side,12,side*38);
                if(shark)
                {
                    for(int k=0;k<5;k++)
                        s.Oval(new Vector3(x*.962f,-.022f,.29f+.04f*k),new Vector3(.013f,.069f,.009f),eye,0,8);
                }
                if(shark||fish)
                    s.Oval(new Vector3(0,side*.149f,-1.02f),new Vector3(.025f,shark&&side==1?.31f:.21f,.083f),dark,0,10);
                else
                    s.Oval(new Vector3(side*.19f,0,-1.06f),new Vector3(.29f,.03f,.107f),dark,0,12,side*28);
            }
            if(!whale)
            for(int i=0;i<=8;i++)
            {
                float f=i/8f;
                s.Ring(new Vector3(0,.115f+(shark?.43f:.33f)*f,-.12f-.16f*f),.047f*(1-f),.21f*(1-f),dark,i>0,10);
            }
            if(dolphin)s.Oval(new Vector3(0,-.066f,.96f),new Vector3(.089f,.062f,.235f),dark);
            if(whale)for(int k=-4;k<=4;k++)
                s.Oval(new Vector3(k*.047f,-.28f+.006f*k*k,.48f),new Vector3(.012f,.018f,.28f),Shape.Tint("A5BAC6"),8);
            return s;
        }

        static Shape SeaTurtle()
        {
            var s=new Shape();var green=Shape.Tint("789353");
            s.Oval(Vector3.zero,new Vector3(.45f,.226f,.58f),Shape.Tint("3B5238"),0,24);
            for(int row=-2;row<=2;row++)
            for(int col=-1;col<=1;col++)
            {
                float y=Mathf.Sqrt(1-.12f*row*row-.29f*col*col);
                s.Oval(new Vector3(.221f*col,.214f*y,row*.184f),new Vector3(.117f,.048f,.103f),
                    Shape.Tint((row+col)%2==0?"B18439":"805532"),-col*19,6);
            }
            s.Oval(new Vector3(0,-.07f,0),new Vector3(.425f,.167f,.55f),Shape.Tint("D8C795"));
            s.Oval(new Vector3(0,0,.61f),new Vector3(.146f,.135f,.216f),green);
            for(int i=-1;i<=1;i+=2)
            {
                s.Oval(new Vector3(.126f*i,.039f,.69f),Vector3.one*.032f,Shape.Tint("0C1C23"));
                s.Oval(new Vector3(.517f*i,-.028f,.22f),new Vector3(.386f,.048f,.129f),green,-18*i,16,32*i);
                s.Oval(new Vector3(.257f*i,-.045f,-.46f),new Vector3(.13f,.04f,.21f),green,0,12,12*i);
            }
            return s;
        }
        void PalmTree(Transform parent,Vector3 ground,int seed,float height)
        {
            var s=new Shape();
            float bend=Mathf.Sin(seed*3.77f)*1.28f;
            Vector3 top=default;
            for(int k=0;k<=32;k++)
            {
                float f=k/32f,r=(.225f-.12f*f)*(k%2==0?1:.86f);
                top=new Vector3(bend*f*f,2*height*f-.53f,.38f*Mathf.Sin(f*3+seed));
                s.Ring(top,r,r,Shape.Tint(k%2==0?"67432C":"B18159"),k>0,9);
            }
            for(int i=0;i<15;i++)
            {
                var q=Quaternion.Euler(0,i*137.51f+seed*39,0);
                float length=1.87f+.57f*Mathf.Sin(i*12.6f+seed*.7f)+.26f*(i%3);
                float up=.4f+.47f*(i%4);
                for(int j=0;j<=18;j++)
                {
                    float t=j/18f;
                    float width=.34f*Mathf.Sin(t*Mathf.PI)*(j%3==1?.71f:1);
                    var center=new Vector3(t*length,up*t*1.65f-2.17f*t*t,.13f*t);
                    Color c=Color.Lerp(Shape.Tint(i%2==0?"136543":"267832"),Shape.Tint("A6C842"),t*.8f);
                    for(int v=0;v<4;v++)
                    {
                        float side=v==0?-1:v==2?1:0;
                        var point=center+new Vector3(Mathf.Abs(side)*.08f,-Mathf.Abs(side)*width*.44f+(v==3?-.026f:0),side*width);
                        s.Point(top+q*point,c*(v==3?.68f:1),new Vector2(t,1));
                    }
                    if(j>0)s.Join(4);
                }
            }
            var tree=Sculpture("Palm",parent,12);
            tree.localPosition=ground;
            tree.GetComponent<MeshFilter>().sharedMesh=Keep(s,"Coconut palm");
        }

        void SwimShark(float x,float z,float t)
        {
            float px=Mathf.Clamp(x-4.6f+1.5f*Mathf.Sin(t*.78f),-13,13),pz=z+7+2*Mathf.Sin(t*.57f);
            float h=Swell.Surface(px,pz,t,motion.Profile);
            shark.SetPositionAndRotation(new Vector3(px,h-.32f+.18f*Mathf.Sin(1.8f*t),pz),
                Quaternion.Euler(0,18*Mathf.Cos(.78f*t),4*Mathf.Sin(t)));
        }
    }
}
