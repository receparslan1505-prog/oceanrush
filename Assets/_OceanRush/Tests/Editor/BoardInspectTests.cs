using System;
using NUnit.Framework;
using UnityEngine;

namespace OceanRush.Tests
{
    public class BoardInspectTests
    {
        [Test]
        public void CardsMatchCatalogPriceOwnershipAndBilingualCopy()
        {
            var save=BaySave.Fresh();
            var citrus=BoardInspect.Of(0,save,false);
            Assert.AreEqual("Citrus",citrus.Name);
            Assert.AreEqual(0,citrus.Price);
            Assert.IsTrue(citrus.Owned);
            Assert.IsTrue(citrus.Equipped);
            Assert.AreEqual("Turunç kısa tahta, üç yüzgeçle çevik dönüş.",citrus.Description);
            var lagoon=BoardInspect.Of(1,save,true);
            Assert.AreEqual("Lagoon",lagoon.Name);
            Assert.AreEqual(Catalog.Price(Category.Board,1),lagoon.Price);
            Assert.AreEqual(75,lagoon.Price);
            Assert.IsFalse(lagoon.Owned);
            Assert.IsFalse(lagoon.Equipped);
            Assert.AreEqual("Long single-fin for smooth glides on mellow lines.",lagoon.Description);
            save.coins=400;
            Assert.IsTrue(save.Equip(Category.Board,1));
            var bought=BoardInspect.Of(1,save,false);
            Assert.IsTrue(bought.Owned);
            Assert.IsTrue(bought.Equipped);
            Assert.IsFalse(BoardInspect.Of(0,save,false).Equipped);
            var names=new System.Collections.Generic.HashSet<string>();
            var tr=new System.Collections.Generic.HashSet<string>();
            var en=new System.Collections.Generic.HashSet<string>();
            for(int i=0;i<Catalog.Names[1].Length;i++)
            {
                var a=BoardInspect.Of(i,save,false);
                var b=BoardInspect.Of(i,save,true);
                Assert.AreEqual(Catalog.Names[1][i],a.Name);
                Assert.AreEqual(Catalog.Price(Category.Board,i),a.Price);
                Assert.AreNotEqual(a.Description,b.Description);
                Assert.IsTrue(names.Add(a.Name) && tr.Add(a.Description) && en.Add(b.Description));
            }
            Assert.AreEqual(BoardInspect.Count,Catalog.Names[1].Length);
            Assert.Throws<ArgumentOutOfRangeException>(()=>BoardInspect.Of(-1,save,false));
            Assert.Throws<ArgumentNullException>(()=>BoardInspect.Of(0,null,false));
        }

        [Test]
        public void DragMapsToYawThenCoastsAndStops()
        {
            var board=new BoardInspect();
            board.Begin(100,1000);
            board.Move(300,.05f);
            Assert.IsTrue(board.Dragging);
            Assert.AreEqual(-BoardInspect.DragDegreesPerWidth*.2f,board.Angle,.01f);
            Assert.Less(board.Velocity,0);
            float held=board.Angle;
            board.Step(1);
            Assert.AreEqual(held,board.Angle);
            board.End();
            Assert.IsFalse(board.Dragging);
            board.Step(.05f);
            Assert.AreNotEqual(held,board.Angle);
            for(int i=0;i<120;i++) board.Step(.05f);
            Assert.AreEqual(0,board.Velocity,BoardInspect.StopSpeed);
            board.Reset();
            Assert.AreEqual(0,board.Angle);
            Assert.AreEqual(0,board.Velocity);
        }

        [Test]
        public void DragVelocityIsSmoothedAndCapped()
        {
            var board=new BoardInspect();
            board.Begin(0,100);
            board.Move(80,.001f);
            Assert.LessOrEqual(Mathf.Abs(board.Velocity),BoardInspect.MaxSpeed+.01f);
            Assert.Less(board.Velocity,0);
            float first=board.Velocity;
            board.Move(81,.001f);
            Assert.LessOrEqual(Mathf.Abs(board.Velocity),BoardInspect.MaxSpeed+.01f);
            Assert.Greater(Mathf.Abs(board.Velocity),Mathf.Abs(first)-.01f);
        }

        [Test]
        public void PoseUsesTheShopTurntableAxis()
        {
            var board=new BoardInspect();
            board.Begin(0,540);
            board.Move(270,.2f);
            Vector3 axis=Quaternion.AngleAxis(17,Vector3.right)*Vector3.up;
            var expected=Quaternion.AngleAxis(board.Angle,axis)*Quaternion.LookRotation(axis,Vector3.right+Vector3.forward*.16f);
            var pose=board.Pose();
            Assert.Less(Quaternion.Angle(expected,pose),.05f);
        }
    }
}
