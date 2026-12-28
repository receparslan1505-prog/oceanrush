using UnityEngine;
using System.IO;
using System;
using System.Globalization;

namespace OceanRush.Tests
{
    internal static class TraverseChecks
    {
        static void Compare(RideLine line)
        {
            var m=new SurfMotion{Profile=new BreakProfile(WaveStyle.Rolling,137,false,0,line)};
            m.Reset();
            var events=File.ReadAllLines("Docs/RideReference/touches.csv");
            var touch=new RideInput();
            int j=1;
            for(int f=0;f<3600;f++)
            {
                while(j<events.Length)
                {
                    var e=events[j].Split(',');
                    if(int.Parse(e[0])!=f)break;
                    var p=new Vector2(int.Parse(e[3]),int.Parse(e[4]));
                    int id=int.Parse(e[1]);
                    if(e[2]=="begin")touch.Begin(id,p,new Rect(0,0,1920,1080));
                    else if(e[2]=="move")touch.Move(id,p,1080);
                    else touch.End(id);
                    j++;
                }
                m.Step(1f/60,touch.Consume(),LaunchMode.Release);
                if(m.Landing.Fallen)throw new Exception("Reference fall "+line+" "+f);
            }
            Debug.Log($"Traverse route {line} {m.Distance:F2} m {m.Jumps} jumps {m.Time:F1} seconds");
            if(m.Time<59.99 || (line==RideLine.Classic && Mathf.Abs(m.Distance-569.0191f)>.001f))
                throw new Exception("Reference drift");
            if(line==RideLine.Classic)return;
            m.Reset();
            bool separated=false;
            for(int i=0;i<600;i++)
            {
                float steer=i<72?1:i<144?-1:0;
                m.Step(1f/60,new RideCommand(new Vector2(steer*m.Profile.Side,0)));
                separated|=!m.Attached;
                if(m.Jumps>0 || m.Speed<4.99f)throw new Exception("Uncommanded launch or speed loss");
            }
            if(!separated || m.Catches==0)throw new Exception("Failed to reconnect "+line);
        }
        static void Visuals(SurfRide ride,Action<string> capture)
        {
            var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
            foreach(WaveStyle style in Enum.GetValues(typeof(WaveStyle)))
            for(int weather=0;weather<2;weather++)
            {
                ride.rideLine=weather==0?RideLine.OpenRight:RideLine.OpenLeft;
                typeof(SurfRide).GetField("breakStyle",flags).SetValue(ride,style);
                typeof(SurfRide).GetField("weather",flags).SetValue(ride,weather);
                typeof(SurfRide).GetField("tube",flags).SetValue(ride,style==WaveStyle.Twin);
                ride.PlayCourse(-4);
                for(int i=1;i<=115;i++)
                {
                    var before=ride.Motion;
                    float steer=0;
                    if(!before.Barrels && before.Distance>57)
                        steer=Mathf.Clamp((-5*before.Profile.Side-before.Lateral)*1.4f-before.CrossSpeed*.14f,-1,1);
                    ride.Advance(.1f,new RideCommand(new Vector2(steer,0)));
                    var m=ride.Motion;
                    float water=Swell.Surface(m.Lateral,m.Distance,(float)m.Time,m.Profile);
                    var p=Camera.main.WorldToViewportPoint(ride.Deck.position+Vector3.up*.75f);
                    if(m.Landing.Fallen || m.Flying || ride.Deck.position.y<water+.049f ||
                       !(p.z>0 && p.x>.05f && p.x<.95f && p.y>.03f && p.y<.97f))
                        throw new Exception($"Traverse {style} {weather} {i} at {m.Distance} viewport {p} fallen {m.Landing.Fallen}");
                    if(i==22 || (i==62 && style==WaveStyle.Twin))
                        capture($"Logs/Line-{style}-{weather}-{i}.png");
                }
                Debug.Log($"Traverse view {style} weather {weather} ok");
            }
        }
        public static void Run(SurfRide ride,Action<string> capture)
        {
            foreach(RideLine line in Enum.GetValues(typeof(RideLine)))Compare(line);
            Visuals(ride,capture);
            Debug.Log("Traverse checks passed");
        }
    }
}