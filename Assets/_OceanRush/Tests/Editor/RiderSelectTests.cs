using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public class RiderSelectTests
    {
        [Test]
        public void CardsMatchCatalogPriceOwnershipShirtAndBilingualCopy()
        {
            var save=BaySave.Fresh();
            var maya=RiderSelect.Of(0,save,false);
            Assert.AreEqual("Maya",maya.Name);
            Assert.AreEqual(0,maya.Price);
            Assert.IsTrue(maya.Owned);
            Assert.IsTrue(maya.Equipped);
            Assert.AreEqual(0,maya.Shortfall);
            Assert.AreEqual(new Color32(0xFF,0x6B,0x27,255),maya.Shirt);
            Assert.AreEqual("Sahilin güneşli yüzü, kısa tahtada çevik.",maya.Description);
            var kai=RiderSelect.Of(1,save,true);
            Assert.AreEqual("Kai",kai.Name);
            Assert.AreEqual(Catalog.Price(Category.Rider,1),kai.Price);
            Assert.AreEqual(150,kai.Price);
            Assert.IsFalse(kai.Owned);
            Assert.IsFalse(kai.Equipped);
            Assert.AreEqual(150,kai.Shortfall);
            Assert.AreEqual(RiderSelect.Shirt(1),kai.Shirt);
            Assert.AreEqual("A calm coastal surfer, steady and measured.",kai.Description);
            save.coins=40;
            Assert.AreEqual(110,RiderSelect.Shortfall(1,save));
            save.coins=400;
            Assert.IsTrue(save.Equip(Category.Rider,1));
            var bought=RiderSelect.Of(1,save,false);
            Assert.IsTrue(bought.Owned);
            Assert.IsTrue(bought.Equipped);
            Assert.AreEqual(0,bought.Shortfall);
            Assert.IsFalse(RiderSelect.Of(0,save,false).Equipped);
            var names=new HashSet<string>();
            var tr=new HashSet<string>();
            var en=new HashSet<string>();
            var shirts=new HashSet<int>();
            for(int i=0;i<Catalog.Names[0].Length;i++)
            {
                var a=RiderSelect.Of(i,save,false);
                var b=RiderSelect.Of(i,save,true);
                Assert.AreEqual(Catalog.Names[0][i],a.Name);
                Assert.AreEqual(Catalog.Price(Category.Rider,i),a.Price);
                Assert.AreEqual(Catalog.Shirts[i],$"{a.Shirt.r:X2}{a.Shirt.g:X2}{a.Shirt.b:X2}");
                Assert.AreNotEqual(a.Description,b.Description);
                Assert.IsTrue(names.Add(a.Name) && tr.Add(a.Description) && en.Add(b.Description));
                Assert.IsTrue(shirts.Add((a.Shirt.r<<16)|(a.Shirt.g<<8)|a.Shirt.b));
            }
            Assert.AreEqual(RiderSelect.Count,Catalog.Names[0].Length);
            Assert.Throws<ArgumentOutOfRangeException>(()=>RiderSelect.Of(-1,save,false));
            Assert.Throws<ArgumentNullException>(()=>RiderSelect.Of(0,null,false));
        }

        [Test]
        public void StartsSettledAndReportsDirection()
        {
            var pick=new RiderSelect();
            Assert.AreEqual(1f,pick.Progress);
            Assert.AreEqual(0,pick.Direction);
            pick.Next();
            Assert.AreEqual(1,pick.Direction);
            Assert.AreEqual(0,pick.Progress);
            pick.Prev();
            Assert.AreEqual(-1,pick.Direction);
            for(int i=0;i<40;i++) pick.Step(.05f);
            Assert.AreEqual(1f,pick.Progress,.001f);
            Assert.AreEqual(0,pick.Direction);
        }

        [Test]
        public void PrevNextAndSwipePassTheThresholdThenBlend()
        {
            var pick=new RiderSelect();
            pick.Reset(0);
            Assert.AreEqual(0,pick.Index);
            Assert.AreEqual(1f,pick.Progress);
            Assert.AreEqual(0,pick.Direction);
            pick.Prev();
            Assert.AreEqual(5,pick.Index);
            Assert.AreEqual(0,pick.Progress);
            pick.Step(.2f);
            Assert.Greater(pick.Progress,0);
            pick.Next();
            pick.Next();
            Assert.AreEqual(1,pick.Index);
            pick.Begin(200,1000);
            pick.Move(200+RiderSelect.SwipeShare*1000*.5f);
            Assert.IsTrue(pick.Dragging);
            Assert.AreEqual(1,pick.Index);
            Assert.IsFalse(pick.End());
            Assert.AreEqual(1,pick.Index);
            pick.Begin(200,1000);
            pick.Move(200+RiderSelect.SwipeShare*1000+10);
            Assert.IsTrue(pick.End());
            Assert.AreEqual(0,pick.Index);
            Assert.AreEqual(0,pick.Progress);
            Assert.AreEqual(-1,pick.Direction);
            for(int i=0;i<40;i++) pick.Step(.05f);
            Assert.AreEqual(1f,pick.Progress,.001f);
            pick.Begin(500,1000);
            pick.Move(500-RiderSelect.SwipeShare*1000-10);
            Assert.IsTrue(pick.End());
            Assert.AreEqual(1,pick.Index);
            Assert.AreEqual(1,pick.Direction);
        }
    }
}
