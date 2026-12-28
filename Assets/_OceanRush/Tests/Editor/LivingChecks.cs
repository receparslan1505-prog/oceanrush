using System;
using UnityEngine;
using System.IO;

namespace OceanRush.Tests
{
    internal static class LivingChecks
    {
        static void Check(bool ok,string message){if(!ok)throw new Exception("Living: "+message);}
        static void Studio(SurfRide ride)
        {
            var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
            var type=typeof(SurfRide);
            void Set(string key,object value)=>type.GetField(key,flags).SetValue(ride,value);
            var save=BaySave.Fresh();save.coins=100000;
            var store=new BayStore("Library/Living-test.json");
            var board=ride.Deck.Find("Shaped board");
            var variants=new System.Collections.Generic.HashSet<Mesh>();
            var heads=new System.Collections.Generic.HashSet<Mesh>();
            for(int i=0;i<12;i++)
            {
                int id=i%6;
                Set("profile",save);Set("lobby",true);
                Set("page",Enum.Parse(type.GetField("page",flags).FieldType,"Shop"));
                void Preview(Category cat,int index)
                {
                    Set("shelf",cat);Set("item",index);
                    type.GetMethod("ApplyCollection",flags).Invoke(ride,null);
                    Check(save.Equip(cat,index),"equip");
                }
                Preview(Category.Board,i);
                var hull=board.GetComponent<MeshFilter>().sharedMesh;
                var finish=board.GetComponent<Renderer>().sharedMaterial;
                Preview(Category.Rider,id);
                Renderer Body()=>id==1?ride.Body.GetComponentInChildren<SkinnedMeshRenderer>():ride.Body.Find("Head").GetComponent<Renderer>();
                Mesh Model()=>id==1?((SkinnedMeshRenderer)Body()).sharedMesh:Body().GetComponent<MeshFilter>().sharedMesh;
                var head=Model();var paint=Body().sharedMaterial;
                store.Save(save);save=store.Load();Set("profile",save);
                ride.PlayCourse(-3);
                Check(save.board==i && save.rider==id && ride.Body.gameObject.activeSelf && head==Model() && paint==Body().sharedMaterial,"rider "+id);
                Check(hull==board.GetComponent<MeshFilter>().sharedMesh && finish==board.GetComponent<Renderer>().sharedMaterial,"board "+i);
                variants.Add(hull);heads.Add(head);
            }
            Check(variants.Count==12 && heads.Count==6,"collection");
            Set("profile",BaySave.Fresh());ride.PlayCourse(-3);
            Debug.Log("Living studio: 12 boards and 6 riders passed");
        }
        public static void Run(SurfRide ride,Action<string> capture)
        {
            Studio(ride);
            var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
            var spawn=typeof(SurfRide).GetMethod("Specimen",flags);
            var camera=Camera.main.transform;
            int[][] groups={new[]{0,1},new[]{2,3},new[]{6,7},new[]{8,9},new[]{4,5}};
            foreach(var pair in groups)
            {
                var stage=Vector3.up*24;
                bool tree=pair[0]==8;
                camera.position=stage+new Vector3(5.8f,.35f,1.9f);camera.LookAt(stage);
                Transform[] models=new Transform[2];
                for(int i=0;i<2;i++)
                {
                    var m=models[i]=(Transform)spawn.Invoke(ride,new object[]{"Compare",pair[i],tree?3.85f:2.55f});
                    m.gameObject.SetActive(true);
                    m.position=stage+(tree?new Vector3(0,-1.85f,i==0?-2:2):Vector3.up*(i==0?1.05f:-1.08f));
                    Check(m.GetComponent<Renderer>().sharedMaterial.shader.isSupported,"shader");
                }
                foreach(float time in new[]{0f,.38f})
                {
                    Shader.SetGlobalVector("_SeaWind",new Vector4(1,0,time,0));
                    capture("Logs/OceanLife-"+pair[0]+(time==0?"a":"b")+".png");
                }
                foreach(var m in models)m.gameObject.SetActive(false);
            }
            ride.rideLine=RideLine.OpenRight;
            ride.PlayCourse(-4);
            for(int i=0;i<28;i++)ride.Advance(.1f,default);
            capture("Logs/OceanLife-bay.png");
            var falls=ride.transform.Find("Island 1/Waterfall");
            Check(falls,"waterfall");
            camera.position=falls.position+new Vector3(-27,6,-8);
            camera.LookAt(falls.position+new Vector3(-9,4,0));
            capture("Logs/OceanLife-falls.png");
            var obstacle=typeof(SurfRide).GetMethod("ClearWater",flags);
            Check(!(bool)obstacle.Invoke(ride,new object[]{0f,108f,1f}),"island");
            var selection=typeof(SurfRide).GetField("weather",flags);
            selection.SetValue(ride,2);ride.PlayCourse(-4);
            ride.Advance(.45f,default);
            Check(ride.transform.Find("Moon jelly").gameObject.activeSelf,"night");
            capture("Logs/OceanLife-night.png");
            Debug.Log("Living comparison passed");
        }
    }
}