using System;
using UnityEngine;

namespace OceanRush
{
    public readonly struct RiderCard
    {
        public readonly int Id, Price, Shortfall;
        public readonly string Name, Description;
        public readonly bool Owned, Equipped;
        public readonly Color32 Shirt;
        public RiderCard(int id,string name,int price,bool owned,bool equipped,int shortfall,string description,Color32 shirt)
        {
            Id=id;Name=name;Price=price;Owned=owned;Equipped=equipped;Shortfall=shortfall;
            Description=description;Shirt=shirt;
        }
    }

    // Shore picker: prev/next, a swipe threshold, and a blend that settles after the index changes.
    public sealed class RiderSelect
    {
        public const int Count=6;
        public const float SwipeShare=.22f;
        public const float SnapRate=9f;
        static readonly string[] BlurbTr={
            "Sahilin güneşli yüzü, kısa tahtada çevik.",
            "Sakin kıyı sörfçüsü, kararlı ve ölçülü.",
            "Keskin bob, dar hatlarda cesur.",
            "Koy kaptanı, uzun çizgileri seven.",
            "Sakin örgü, resif kıvrımlarında dikkatli.",
            "Açık deniz, geniş omuzlu ve sabırlı."
        };
        static readonly string[] BlurbEn={
            "The sunny face of the shore, nimble on a shortboard.",
            "A calm coastal surfer, steady and measured.",
            "Sharp bob, bold on tight lines.",
            "Bay captain who favours long lines.",
            "Quiet braid, careful through reef bends.",
            "Open-water rider, broad-shouldered and patient."
        };

        public int Index { get; private set; }
        public int Direction { get; private set; }
        public float Motion { get; private set; }
        public float Progress { get; private set; } = 1f;
        public bool Dragging { get; private set; }
        float origin, width=1f, drag;

        public static Color32 Shirt(int id)
        {
            if(id<0 || id>=Catalog.Shirts.Length) throw new ArgumentOutOfRangeException(nameof(id));
            string h=Catalog.Shirts[id];
            return new Color32(Convert.ToByte(h.Substring(0,2),16),Convert.ToByte(h.Substring(2,2),16),
                Convert.ToByte(h.Substring(4,2),16),255);
        }

        public static int Shortfall(int id,BaySave save)
        {
            if(save==null) throw new ArgumentNullException(nameof(save));
            if(save.Owns(Category.Rider,id)) return 0;
            return Mathf.Max(0,Catalog.Price(Category.Rider,id)-save.coins);
        }

        public static RiderCard Of(int id,BaySave save,bool english)
        {
            if(id<0 || id>=Catalog.Names[0].Length) throw new ArgumentOutOfRangeException(nameof(id));
            if(save==null) throw new ArgumentNullException(nameof(save));
            bool owned=save.Owns(Category.Rider,id);
            return new RiderCard(id,Catalog.Names[0][id],Catalog.Price(Category.Rider,id),owned,save.rider==id,
                Shortfall(id,save),english?BlurbEn[id]:BlurbTr[id],Shirt(id));
        }

        public void Reset(int index=0)
        {
            Index=Wrap(index);
            Motion=drag=0;
            Progress=1f;
            Direction=0;
            Dragging=false;
            width=1f;
        }

        public void Prev()=>Turn(-1);
        public void Next()=>Turn(1);

        public void Begin(float x,float screenWidth)
        {
            Dragging=true;
            width=Mathf.Max(1f,screenWidth);
            origin=x;
            drag=Motion=0;
        }

        public void Move(float x)
        {
            if(!Dragging) return;
            drag=(x-origin)/width;
            Motion=Mathf.Clamp(drag,-1f,1f);
            Progress=1f-Mathf.Clamp01(Mathf.Abs(Motion)/SwipeShare);
            Direction=Motion>0?-1:Motion<0?1:0;
        }

        public bool End()
        {
            if(!Dragging) return false;
            Dragging=false;
            bool swapped=Mathf.Abs(drag)>=SwipeShare;
            if(swapped)
            {
                Direction=drag>0?-1:1;
                Index=Wrap(Index+Direction);
            }
            else Direction=0;
            Motion=0;
            drag=0;
            Progress=swapped?0:1f;
            return swapped;
        }

        public void Step(float dt)
        {
            if(Dragging || dt<=0) return;
            Progress=Mathf.MoveTowards(Progress,1f,SnapRate*dt);
            Motion=Mathf.MoveTowards(Motion,0,SnapRate*dt);
            if(Progress>=1f) Direction=0;
        }

        void Turn(int step)
        {
            if(Dragging) return;
            Index=Wrap(Index+step);
            Motion=0;
            Progress=0;
            Direction=step>0?1:-1;
        }

        static int Wrap(int id)
        {
            int n=Catalog.Names[0].Length;
            return ((id%n)+n)%n;
        }
    }
}
