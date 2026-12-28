using System;
using System.IO;
using UnityEngine;

namespace OceanRush
{
    public sealed partial class SurfRide
    {
        Championship cup;
        ChampionshipStore cupStore;
        SharedRoute? cupRoute;
        int RideWorld=>cupRoute?.World??profile.world;
        int TimedSeconds=>cupRoute?.Seconds??60;
        internal static string StreakDays(int days)=>days==1?"1 day":$"{days} days";

        void QuestMenu()
        {
            title.text=L("Görevler","Quests");
            var streak=DailyStreak.Status(profile,DateTime.UtcNow);
            caption.text=L($"Günlük seri  {streak.Count} gün    •    En iyi  {streak.Best}    •    Sıradaki  +{streak.NextReward}",
                $"Daily streak  {StreakDays(streak.Count)}    •    Best  {streak.Best}    •    Next  +{streak.NextReward}");
            for(int j=0;j<3;j++)
            {
                int id=j;
                var goal=profile.Challenge(id);
                string period=id==0?L("Günlük","Daily"):id==1?L("Haftalık","Weekly"):L("Başarım","Milestone");
                string prize=goal.Claimed?L("Alındı","Claimed"):"+"+goal.Prize;
                Button($"{period} • {goal.Title(profile.english)}    {goal.Progress}/{goal.Target}    {prize}",
                    .045f,.463f-.174f*j,.68f,.149f,goal.Ready?()=>SaveOption(()=>profile.Claim(id,DateTime.UtcNow)):null,true);
            }
            bool claim=streak.Pending>0 && !streak.ClockRollback;
            string payout=streak.Pending>0?L("Seriyi al","Claim streak")+"  +"+streak.Pending:
                streak.PlayedToday?L("Seri alındı","Claimed"):L("Bugün sür","Ride today");
            Button(payout,.74f,.463f,.215f,.149f,claim?()=>SaveOption(()=>DailyStreak.Claim(profile,DateTime.UtcNow)):null,true);
            Button(L("Şampiyona","Championship"),.74f,.289f,.215f,.149f,OpenCup);
            var rewards=DailyStreak.Cycle(streak.PlayedToday?streak.Count:streak.Count+1);
            string cycle="";
            for(int i=0;i<rewards.Length;i++)
                cycle+=i+1==streak.CycleDay?$"  [{rewards[i]}]":$"  {rewards[i]}";
            footer.text=streak.ClockRollback?L("Cihaz saatini kontrol et • Seri beklemede","Check device time • Streak paused"):
                (streak.GraceReady?L("1 gün af","1 grace day"):L("Af kullanıldı","Grace used"))+"    • "+cycle+"    •    00:00 UTC";
        }

        void SaveCup()
        {
            if(automated)return;
            try { cupStore.Save(cup); }
            catch(Exception ex) when(ex is IOException || ex is UnauthorizedAccessException)
            {
                notice=L("Şampiyona kaydedilemedi","Could not save championship");
                Debug.LogWarning("Ocean Rush championship save failed: "+ex.Message);
            }
        }

        void OpenCup()
        {
            cupStore??=ChampionshipStore.Default();
            if(!automated)cup??=cupStore.Load();
            // A power loss can leave an older cup file after the profile was paid.
            bool create=cup==null || cup.State.paid || profile.championshipPaid==cup.State.id;
            if(create)cup=Championship.For(profile,DateTime.UtcNow);
            Menu(Page.Cup);
            if(create)SaveCup();
            else if(cup.Finished)
            {
                cup.ClaimPrize(profile);
                if(Persist())SaveCup();
                RefreshPanel();
            }
        }

        void CupMenu()
        {
            string league=cup.League switch{
                ChampionshipLeague.Bronze=>L("Bronz","Bronze"),ChampionshipLeague.Silver=>L("Gümüş","Silver"),_=>L("Altın","Gold")};
            title.text=L("Şampiyona","Championship")+"  •  "+league;
            var next=cup.Finished?default:cup.Route(cup.Current);
            caption.text=cup.Finished?L($"Final  •  {cup.PlayerRank}. sıra    +{cup.Prize} altın",$"Final  •  Rank {cup.PlayerRank}    +{cup.Prize} gold"):
                $"{L("Etap","Stage")} {cup.Current+1}/{cup.Stages}    •    {Catalog.Names[2][next.World]}    •    {next.Seconds} s";
            foreach(var row in cup.Standings())
            {
                string who=row.Player?L("Sen","You"):L("Bilgisayar","CPU");
                string label=$"{row.Rank}.   {row.Name} ({who})     •     {row.Points} {L("puan","pts")}     •     {L("Skor","Score")}  {row.Score}";
                Button(label,.045f,.55f-.092f*(row.Rank-1),.91f,.082f,null);
                if(row.Player)buttons[used-1].label.color=Aqua;
            }
            if(!cup.Finished)
                Button(cup.Current==0?L("Başla","Start"):L("Sonraki etap","Next stage"),.045f,.09f,.446f,.082f,()=>PlayCourse(-2,next),true);
            else Button(L("Görevler","Quests"),.045f,.09f,.446f,.082f,()=>{GoHome();Menu(Page.Quests);},true);
            Button(L("Koy","Home"),.509f,.09f,.446f,.082f,GoHome);
            footer.text=L("Düşüşte skor sayılır • Koy ile etabı yeniden dene","Falls count • Home leaves the stage open for retry");
            if(finished)
            {
                string reason=motion.Landing.Fallen?RideHud.FallReason(motion.Landing.Cause,profile.english):L("Süre doldu","Time up");
                footer.text=$"{reason}    •    {RideHud.LastLanding(motion.Landing,profile.english)}    •    {L("Etap","Stage")} {cup.Current}  +{cup.StagePoints(cup.Current-1,0)} {L("puan","pts")}";
            }
            if(notice.Length>0)footer.text=notice;
        }
    }
}
