using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace OceanRush
{
    // Keeps a short, capped list of errors on the device. Nothing is sent anywhere.
    public sealed class LocalErrorLog : IDisposable
    {
        public const string FileName="errors.log";
        public const int MaxEntries=20, MaxLength=1200;
        readonly string path;
        readonly List<string> entries=new List<string>();
        readonly HashSet<string> seen=new HashSet<string>();
        readonly string version;
        bool attached;

        public LocalErrorLog(string file,string appVersion){ path=file;version=appVersion??""; }
        public static LocalErrorLog Default()=>new LocalErrorLog(Path.Combine(Application.persistentDataPath,FileName),Application.version);
        public IReadOnlyList<string> Entries=>entries;

        public void Attach()
        {
            if(attached) return;
            Application.logMessageReceived+=OnLog;
            attached=true;
        }
        public void Dispose()
        {
            if(!attached) return;
            Application.logMessageReceived-=OnLog;
            attached=false;
        }

        void OnLog(string message,string stack,LogType type)=>Record(message,stack,type,DateTime.UtcNow);

        public static bool Keeps(LogType type)=>type==LogType.Error || type==LogType.Exception || type==LogType.Assert;

        public bool Record(string message,string stack,LogType type,DateTime utc)
        {
            if(!Keeps(type) || entries.Count>=MaxEntries) return false;
            string body=(message??"")+"\n"+(stack??"");
            if(body.Length>MaxLength) body=body.Substring(0,MaxLength);
            if(!seen.Add(body)) return false;
            entries.Add($"[{utc.ToString("yyyy-MM-dd HH:mm:ss",System.Globalization.CultureInfo.InvariantCulture)}Z] {version} {type}: {body.TrimEnd()}");
            try
            {
                var text=new StringBuilder();
                foreach(var e in entries) text.Append(e).Append("\n\n");
                File.WriteAllText(path,text.ToString());
            }
            catch(Exception ex) when(ex is IOException || ex is UnauthorizedAccessException) { }
            return true;
        }
    }
}
