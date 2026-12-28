using UnityEngine;
using System.Collections.Generic;

namespace OceanRush
{
    public sealed partial class SurfRide
    {
        readonly Dictionary<string,Mesh>[] wardrobe=new Dictionary<string,Mesh>[6];
        int displayedRider=-1;
        private void BuildRider()
        {
            Deck=Group("Board",transform);
            boardHull=Sculpture("Shaped board",Deck,6);
            Body=Group("Surfer",Deck);
            foreach(string key in new[]{"Shorts","Rash guard","Collar","Head","Front foot","Rear foot"})
                Sculpture(key,Body);
            foreach(string side in new[]{" L"," R"})
            foreach(string key in new[]{"Shin","Board shorts","Sleeve","Forearm","Hand"})
                Sculpture(key+side,Body);
            Body.Find("Front foot").SetLocalPositionAndRotation(new Vector3(.018f,.108f,.42f),Quaternion.Euler(0,-26,0));
            Body.Find("Rear foot").SetLocalPositionAndRotation(new Vector3(.018f,.108f,-.42f),Quaternion.Euler(0,8,0));
            rider=new RiderPose(Body);
            FitRider(0);FitBoard(0);
        }
        void FitRider(int id)
        {
            if(displayedRider==id)return;
            displayedRider=id;
            if(id==0 && rider.Maya==null)
            {
                rider.Maya=new MayaRig(Body);
                owned.Add(rider.Maya.Skin);
                owned.Add(rider.Maya.Fabric);
            }
            if(rider.Maya!=null)rider.Maya.Root.SetActive(id==0);
            if(id==1 && rider.Kai==null)
            {
                rider.Kai=new KaiRig(Body);
                owned.Add(rider.Kai.Skin);
                owned.Add(rider.Kai.Fabric);
            }
            if(rider.Kai!=null)rider.Kai.Root.SetActive(id==1);
            var parts=id==0?null:(wardrobe[id]??=Tailor(id));
            foreach(Transform t in Body)
            {
                if(!t.TryGetComponent<MeshFilter>(out var filter))continue;
                t.gameObject.SetActive(id!=0 && id!=1);
                if(id==0)continue;
                string key=t.name;
                if(key.EndsWith(" L")||key.EndsWith(" R")) key=key.Substring(0,key.Length-2);
                if(key.EndsWith("foot"))key="Foot";
                filter.sharedMesh=parts[key];
            }
            rider.Style=id;
            rider.Update(motion,0,0);
        }
        Dictionary<string,Mesh> Tailor(int id)
        {
            var parts=new Dictionary<string,Mesh>();
            Color skin=Shape.Tint(Skin[id]),top=Shape.Tint(Catalog.Shirts[id]),dark=Shape.Tint("102138"),
                band=Shape.Tint(new[]{"FFE4A1","EDFFFF","FFCD72","00DBD7","F7D9FF","FF8054"}[id]);
            float build=RiderPose.Build[id];
            top.a=dark.a=.5f;
            void Save(string key,Shape shape)=>parts.Add(key,Keep(shape,Catalog.Names[0][id]+" "+key));
            void Segment(string key,params (float y,float x,float z,Color c)[] sections)
            {
                var section=new Shape();
                for(int j=0;j<sections.Length;j++)
                {
                    var r=sections[j];
                    section.Ring(Vector3.up*r.y,r.x*build,r.z*build,r.c,j>0);
                }
                Save(key,section);
            }
            bool full=id==3||id==4,vest=id==1||id==5;
            var calf=full?dark:skin;
            Segment("Shin",(-1.17f,0,0,calf),(-1,.044f,.04f,calf),(-.68f,.042f,.036f,calf),
                (-.03f,.069f,.057f,calf),(.31f,.076f,.061f,calf),(.79f,.061f,.054f,calf),
                (1,.07f,.062f,calf),(1.18f,0,0,calf));
            float hem=id==0?.12f:id==2?.36f:id==5?-.91f:-.53f;
            var pants=id==1?top:dark;
            Segment("Board shorts",(-1.24f,0,0,calf),(-1,.07f,.062f,calf),(hem-.04f,.094f,.078f,calf),
                (hem,.11f,.093f,band),(hem+.09f,.11f,.093f,band),(hem+.11f,.109f,.093f,pants),
                (.85f,.115f,.10f,pants),(1.23f,.066f,.064f,pants),(1.26f,0,0,pants));
            var trunks=new Shape();
            trunks.Oval(Vector3.zero,new Vector3(.137f*build,.119f,.186f*build),pants,0,20);
            Save("Shorts",trunks);
            var chest=id==3?dark:top;
            float waist=id%2==0?.129f:.151f;
            float cut=id==2?-.39f:-.76f;
            Segment("Rash guard",(-1.22f,.094f,.14f,pants),(-1,.115f,.175f,pants),
                (-.89f,.115f,.168f,band),(-.81f,.112f,.16f,band),(-.8f,.108f,.158f,id==2?skin:chest),
                (cut-.01f,.103f,waist,id==2?skin:chest),(cut,.108f,waist,chest),
                (.05f,.120f,.158f,chest),(.39f,.135f,.188f,chest),(.48f,.135f,.19f,band),
                (.59f,.132f,.197f,band),(.61f,.13f,.201f,id==4?dark:chest),
                (.83f,.115f,.21f,id==4?dark:chest),(1,.094f,.173f,chest),(1.19f,.068f,.078f,dark));
            Segment("Collar",(-1,.075f,.077f,skin),(1,.063f,.063f,skin));
            var sleeve=vest?skin:top;
            var lower=full?top:skin;
            Segment("Sleeve",(-1.62f,0,0,sleeve),(-1.38f,.062f,.064f,sleeve),(-1,.081f,.081f,sleeve),(-.48f,.074f,.073f,sleeve),
                (-.17f,.068f,.068f,vest?skin:band),(-.11f,.067f,.067f,vest?skin:band),
                (-.09f,.062f,.062f,lower),(.88f,.047f,.046f,lower),(1.31f,0,0,lower));
            Segment("Forearm",(-1.34f,0,0,lower),(-1,.049f,.049f,lower),(-.58f,.057f,.055f,lower),
                (.47f,.039f,.038f,lower),(.65f,.042f,.042f,dark),(.86f,.041f,.041f,dark),(1,.033f,.034f,skin));
            var hand=new Shape();
            hand.Oval(Vector3.zero,new Vector3(.045f,.025f,.059f),skin);
            for(int i=0;i<4;i++) hand.Oval(new Vector3((i-1.5f)*.019f,-.008f,.059f),
                new Vector3(.0105f,.012f,.038f-.004f*Mathf.Abs(i-1)),skin,0,8);
            hand.Oval(new Vector3(.044f,0,.014f),new Vector3(.016f,.015f,.043f),skin,0,8,32);
            Save("Hand",hand);
            var foot=new Shape();
            foot.Oval(Vector3.zero,new Vector3(.123f,.04f,.052f),skin);
            foot.Oval(new Vector3(-.052f,.018f,0),new Vector3(.067f,.051f,.048f),skin);
            for(int i=0;i<5;i++)foot.Oval(new Vector3(.105f-.004f*i,-.019f,.019f*(i-2)),new Vector3(.028f,.014f,.011f),skin,0,8);
            Save("Foot",foot);
            Save("Head",Portrait(id,skin,Shape.Tint(Hair[id]),band));
            return parts;
        }
        static Shape Portrait(int id,Color skin,Color hair,Color band)
        {
            var s=new Shape();
            hair.a=.08f;
            var line=Shape.Tint("241724");
            // Maya's knot, Lena's bob, Deniz's peaked cap, Nora's braid and Atlas's mane.
            if(id==2)for(int side=-1;side<=1;side+=2)
                s.Oval(new Vector3(-.06f,-.028f,.096f*side),new Vector3(.097f,.135f,.046f),hair,-18);
            if(id==3)
            {
                s.Oval(new Vector3(-.02f,.101f,0),new Vector3(.147f,.105f,.133f),line);
                s.Oval(new Vector3(.139f,.075f,0),new Vector3(.105f,.014f,.126f),band,-8);
            }
            if(id==5)s.Oval(new Vector3(-.139f,.033f,0),new Vector3(.11f,.19f,.145f),hair,12);
            float jaw=new[]{.062f,.084f,.056f,.081f,.069f,.091f}[id];
            float eye=.045f+(id%3)*.003f;
            s.Ring(new Vector3(.043f,-.14f,0),.028f,.032f,skin,false);
            s.Ring(new Vector3(.018f,-.109f,0),.083f,jaw,skin,true);
            s.Ring(new Vector3(.004f,-.05f,0),.11f,.101f,skin,true);
            s.Ring(Vector3.zero,.11f,.107f,skin,true);
            s.Ring(Vector3.up*.065f,.105f,.104f,skin,true);
            s.Ring(Vector3.up*.12f,.062f,.07f,skin,true);
            s.Ring(Vector3.up*.13f,0,0,skin,true);
            s.Oval(new Vector3(.111f,-.029f,0),new Vector3(.017f+(id%3)*.003f,.031f,.016f),skin,-10);
            s.Oval(new Vector3(.106f,-.077f,0),new Vector3(.005f,.006f,.029f),Color.Lerp(skin,Shape.Tint("702F39"),.65f));
            for(int sign=-1;sign<=1;sign+=2)
            {
                s.Oval(new Vector3(-.009f,-.028f,.103f*sign),new Vector3(.021f,.035f,.016f),skin);
                s.Oval(new Vector3(.099f,-.012f,eye*sign),new Vector3(.008f,.009f,.021f),Shape.Tint("FFF1E1"),0,12,sign*25);
                s.Oval(new Vector3(.106f,-.012f,eye*sign),new Vector3(.006f,.009f,.01f),line);
                s.Oval(new Vector3(.111f,-.009f,eye*sign+.003f),Vector3.one*.0027f,Color.white);
                s.Oval(new Vector3(.101f,.012f,eye*sign),new Vector3(.007f,.007f,.029f),hair,0,12,sign*25);
                if(id==4 || id==1)s.Oval(new Vector3(.11f,-.011f,eye*sign),new Vector3(.013f,.026f,.047f),Shape.Tint("123849"),0,16,sign*20);
            }
            s.Oval(new Vector3(-.024f,.071f,0),new Vector3(.136f,.109f,.126f),hair,0,20);
            s.Oval(new Vector3(-.086f,.008f,0),new Vector3(.054f,.104f,.112f),hair);
            if(id==0 || id==4)
            {
                s.Oval(new Vector3(-.105f,.157f,0),new Vector3(.081f,.079f,.083f),hair);
                if(id==4)for(int j=0;j<8;j++)
                    s.Oval(new Vector3(-.154f-.016f*j,.149f-.047f*j,0),Vector3.one*( .055f-j*.003f),hair);
            }
            if(id==1)
            {
                s.Oval(new Vector3(-.009f,.091f,0),new Vector3(.156f,.112f,.14f),line);
                s.Oval(new Vector3(.13f,.065f,0),new Vector3(.104f,.014f,.129f),band,-7);
            }
            if(id==2 || id==5)
            for(int j=0;j<26;j++)
            {
                float a=j*2.4f;
                s.Oval(new Vector3(-.039f+.101f*Mathf.Cos(a),.109f+.056f*Mathf.Sin(j*1.7f)+.063f*Mathf.Max(0,Mathf.Cos(a)),.104f*Mathf.Sin(a)),
                    new Vector3(.061f,id==2?.079f:.105f,.055f),hair*(.84f+.15f*Mathf.Cos(j)),id==5?35:0);
            }
            if(id==3 || id==0)s.Oval(new Vector3(.0f,.05f,0),new Vector3(.136f,.029f,.131f),band,4);
            if(id==3 || id==5)s.Oval(new Vector3(.042f,-.125f,0),new Vector3(.066f,.034f,.073f),hair);
            return s;
        }
    }
}
