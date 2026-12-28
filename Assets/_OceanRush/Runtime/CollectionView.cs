using UnityEngine;

namespace OceanRush
{
    public sealed partial class SurfRide
    {
        static readonly string[] Hair={"251B31","281F21","AF5128","100F20","5B3440","E8B964"};
        static readonly string[] Skin={"BA6743","764230","EAB593","D08A5F","8A4F38","B77851"};
        static readonly string[] Boards={"FFF1CA","5EFFC9","FF9A86","FFD676","FFDF46","F6A5FF","CEE6FF","163854","0C749D","614698","EF5724","6D7BDF"};
        int tintedWorld=-1;
        void ApplyCollection()
        {
            int rider=cupRoute.HasValue?cup.State.rider:profile.rider,b=profile.board,w=RideWorld;
            if(lobby && page==Page.Shop)
            {
                if(shelf==Category.Rider) rider=item;
                if(shelf==Category.Board) b=item;
                if(shelf==Category.World) w=item;
            }
            FitRider(rider);
            FitBoard(b);
            bool preview=page==Page.Shop && shelf==Category.Board && lobby;
            Body.gameObject.SetActive(!preview);
            if(preview)TurnBoard();
            else boardHull.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
            Shader.SetGlobalFloat("_RushWorld",w);
            if(tintedWorld!=w)
            foreach(var island in islands)
            {
                foreach(Transform t in island)
                {
                    if(t.name=="Sand") t.GetComponent<MeshRenderer>().sharedMaterial=Paint(w==1?"D2745B":w==2?"FF8B91":"FFD399");
                    if(t.name=="Frond") t.GetComponent<MeshRenderer>().sharedMaterial=Paint(w==1?"824964":w==2?"46E2CE":"52B94A");
                    if(t.name=="Palm") t.gameObject.SetActive(w!=2);
                    if(t.name=="Frond") t.gameObject.SetActive(w!=2);
                    if(t.name=="Coral") t.gameObject.SetActive(w==2);
                }
            }
            tintedWorld=w;
            waterQuality=profile.eco?0:1;
            int side=profile.eco?81:Swell.Side;
            if(vertices.Length!=side*side)
            {
                vertices=new Vector3[side*side];
                ocean.Clear();
                ocean.vertices=vertices;
                ocean.triangles=Swell.Indices(side);
                Swell.Fill(vertices,motion.Lateral,motion.Distance,(float)motion.Time,motion.Profile);
                ocean.vertices=vertices;
                ocean.RecalculateNormals();
            }
            if(Application.isMobilePlatform) Application.targetFrameRate=profile.eco?30:60;
            if(lobby)FrameProduct(preview);
        }
    }
}
