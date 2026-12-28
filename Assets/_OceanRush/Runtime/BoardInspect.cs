using System;
using UnityEngine;

namespace OceanRush
{
    public readonly struct BoardCard
    {
        public readonly int Id, Price;
        public readonly string Name, Description;
        public readonly bool Owned, Equipped;
        public BoardCard(int id,string name,int price,bool owned,bool equipped,string description)
        {
            Id=id;Name=name;Price=price;Owned=owned;Equipped=equipped;Description=description;
        }
    }

    // Shop turntable: drag maps to yaw, release keeps spin, damping coasts to a stop.
    public sealed class BoardInspect
    {
        public const float DragDegreesPerWidth=540f;
        public const float Damping=2.8f;
        public const float StopSpeed=4f;
        public const float MaxSpeed=720f;
        public const float VelocitySmooth=10f;
        public const int Count=12;
        static readonly string[] BlurbTr={
            "Turunç kısa tahta, üç yüzgeçle çevik dönüş.",
            "Uzun tek yüzgeç, sakin hatlarda dengeli kayış.",
            "Kırlangıç kuyruk, iki yüzgeçle hızlı kıvrımlar.",
            "İğne burun gun, tek yüzgeçle uzun çizgiler.",
            "Dar üç yüzgeç, dik tepelerde hızlı yanıt.",
            "Dört yüzgeç, tutuş ve hızı dengeler.",
            "Uzun üç yüzgeç, büyük dalgada hız taşır.",
            "Kısa iki yüzgeç, küçük dalgada çevik.",
            "İnce dört yüzgeç, serin sularda tutar.",
            "Geniş kırlangıç, resif kıvrımlarında döner.",
            "En uzun tek yüzgeç, açık denizde süzülür.",
            "İnce gece tahtası, üç yüzgeçle hassas."
        };
        static readonly string[] BlurbEn={
            "Citrus shortboard with three fins for snappy turns.",
            "Long single-fin for smooth glides on mellow lines.",
            "Swallow tail twin-fin that bites into tight bends.",
            "Pin-nose gun with a single fin for long lines.",
            "Narrow thruster that answers quickly on steep faces.",
            "Quad setup that balances grip and speed.",
            "Long thruster that carries speed on bigger waves.",
            "Short twin-fin, lively on small waves.",
            "Slim quad that holds in cooler water.",
            "Wide swallow that pivots through reef bends.",
            "The longest single-fin, glides in open water.",
            "A slim night board, precise on three fins."
        };

        public float Angle { get; private set; }
        public float Velocity { get; private set; }
        public bool Dragging { get; private set; }
        float origin, start, last, width=1f;

        public static BoardCard Of(int id,BaySave save,bool english)
        {
            if(id<0 || id>=Catalog.Names[1].Length) throw new ArgumentOutOfRangeException(nameof(id));
            if(save==null) throw new ArgumentNullException(nameof(save));
            bool owned=save.Owns(Category.Board,id);
            return new BoardCard(id,Catalog.Names[1][id],Catalog.Price(Category.Board,id),
                owned,save.board==id,english?BlurbEn[id]:BlurbTr[id]);
        }

        public void Reset()
        {
            Angle=Velocity=0;
            Dragging=false;
            width=1f;
        }

        public void Begin(float x,float screenWidth)
        {
            Dragging=true;
            width=Mathf.Max(1f,screenWidth);
            origin=x;
            start=Angle;
            last=x;
            Velocity=0;
        }

        public void Move(float x,float dt)
        {
            if(!Dragging) return;
            Angle=start-(x-origin)*DragDegreesPerWidth/width;
            if(dt>1e-4f)
            {
                float raw=Mathf.Clamp(-(x-last)*DragDegreesPerWidth/width/dt,-MaxSpeed,MaxSpeed);
                float k=1f-Mathf.Exp(-VelocitySmooth*dt);
                Velocity=Mathf.Lerp(Velocity,raw,k);
            }
            last=x;
        }

        public void End()=>Dragging=false;

        public void Step(float dt)
        {
            if(Dragging || dt<=0) return;
            if(Mathf.Abs(Velocity)<StopSpeed)
            {
                Velocity=0;
                return;
            }
            Angle+=Velocity*dt;
            Velocity*=Mathf.Exp(-Damping*dt);
        }

        // Same axis as TouchDeck.TurnBoard so the shop can swap the call later.
        public Quaternion Pose()
        {
            Vector3 axis=Quaternion.AngleAxis(17,Vector3.right)*Vector3.up;
            return Quaternion.AngleAxis(Angle,axis)*Quaternion.LookRotation(axis,Vector3.right+Vector3.forward*.16f);
        }
    }
}
