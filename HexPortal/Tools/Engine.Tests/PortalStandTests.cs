using System.Linq;
using HexPortal.Core;
using HexPortal.Core.Data;
using NUnit.Framework;

namespace HexPortal.Tests
{
    // GDD v4.5 W-01: only the Portal Bearer (U-44) may stand on the Portal; other units pass over it but never end there.
    public class PortalStandTests
    {
        static readonly PlayerId A = PlayerId.A, B = PlayerId.B;
        static Hex H(int q, int r) => new Hex(q, r);

        [Test]
        public void W01_ANonBearerCannotStopOnThePortal()
        {
            var b = new TestBoard();
            int u = b.Unit(UnitClass.Archer, A, H(1, 0));
            var s = b.Build();
            Assert.That(Movement.Destinations(s, s.GetUnit(u)), Does.Not.Contain(Board.Portal));
            Assert.Throws<IllegalCommandException>(() => Engine.Apply(s, new MoveCommand(A, u, Board.Portal)));
        }

        [Test]
        public void W01_ANonBearerMayPassOverThePortal()
        {
            var b = new TestBoard();
            int u = b.Unit(UnitClass.Archer, A, H(1, 0));
            var s = b.Build();
            // (-1,0) is 2 steps away and the only middle cell is the Portal.
            Engine.Apply(s, new MoveCommand(A, u, H(-1, 0)));
            Assert.That(s.GetUnit(u).Pos, Is.EqualTo(H(-1, 0)));
        }

        [Test]
        public void W01_TheBearerMayStopOnThePortal()
        {
            var b = new TestBoard();
            int u = b.Unit(UnitClass.PortalBearer, A, H(1, 0));
            var s = b.Build();
            Engine.Apply(s, new MoveCommand(A, u, Board.Portal));
            Assert.That(s.GetUnit(u).Pos, Is.EqualTo(Board.Portal));
        }

        [Test]
        public void W01_U43_AFlyerCannotStopOnThePortal()
        {
            var b = new TestBoard();
            int u = b.Unit(UnitClass.Flyer, A, H(1, 0));
            var s = b.Build();
            var dest = Movement.Destinations(s, s.GetUnit(u));
            Assert.That(dest, Does.Not.Contain(Board.Portal));
            Assert.That(dest, Does.Contain(H(-1, 0)));
        }

        [Test]
        public void W01_T05_TheMoveAttackApproachIsNeverThePortal()
        {
            var b = new TestBoard();
            int g = b.Unit(UnitClass.Guardian, A, H(1, 0));
            b.Unit(UnitClass.Archer, B, H(-1, 0)); // the only reachable cell next to it is the Portal
            var s = b.Build();
            Assert.That(Engine.GetLegalCommands(s, A).OfType<MoveAttackCommand>().Any(c => c.UnitId == g), Is.False);
            Assert.Throws<IllegalCommandException>(() => Engine.Apply(s, new MoveAttackCommand(A, g, Board.Portal, H(-1, 0))));
        }

        [Test]
        public void W01_C18_APushThatWouldStopOnThePortalStopsOneCellEarlier_WithCollision()
        {
            var b = new TestBoard().Mana(A, 1);
            b.Unit(UnitClass.Archer, A, H(1, 1));
            int g = b.Unit(UnitClass.Guardian, B, H(2, 0));
            int push = b.Hand(A, "C-18");
            var s = b.Build();
            Engine.Apply(s, new PlayCardCommand(A, push, H(2, 0), 3)); // (2,0) -> (1,0) -> Portal
            Assert.That(s.GetUnit(g).Pos, Is.EqualTo(H(1, 0)));
            Assert.That(s.GetUnit(g).Health, Is.EqualTo(Unit.DefOf(UnitClass.Guardian).Health - Catalog.PushCollisionDamage));
        }

        [Test]
        public void W01_C18_APushedUnitPassesOverThePortal_NoCollision()
        {
            var b = new TestBoard().Mana(A, 1);
            b.Unit(UnitClass.Archer, A, H(1, 1));
            int g = b.Unit(UnitClass.Guardian, B, H(1, 0));
            int push = b.Hand(A, "C-18");
            var s = b.Build();
            Engine.Apply(s, new PlayCardCommand(A, push, H(1, 0), 3)); // (1,0) -> Portal -> (-1,0)
            Assert.That(s.GetUnit(g).Pos, Is.EqualTo(H(-1, 0)));
            Assert.That(s.GetUnit(g).Health, Is.EqualTo(Unit.DefOf(UnitClass.Guardian).Health));
        }

        [Test]
        public void W01_C18_APushedFlyerAlsoStopsBeforeThePortal()
        {
            var b = new TestBoard().Mana(A, 1);
            b.Unit(UnitClass.Archer, A, H(1, 1));
            int f = b.Unit(UnitClass.Flyer, B, H(2, 0));
            int push = b.Hand(A, "C-18");
            var s = b.Build();
            Engine.Apply(s, new PlayCardCommand(A, push, H(2, 0), 3));
            Assert.That(s.GetUnit(f).Pos, Is.EqualTo(H(1, 0)));
            Assert.That(s.GetUnit(f).Health, Is.EqualTo(Unit.DefOf(UnitClass.Flyer).Health - Catalog.PushCollisionDamage));
        }

        [Test]
        public void W01_C18_APushedBearerMayStopOnThePortal()
        {
            var b = new TestBoard().Mana(A, 1);
            b.Unit(UnitClass.Archer, A, H(1, 1));
            int br = b.Unit(UnitClass.PortalBearer, B, H(2, 0));
            int push = b.Hand(A, "C-18");
            var s = b.Build();
            Engine.Apply(s, new PlayCardCommand(A, push, H(2, 0), 3));
            Assert.That(s.GetUnit(br).Pos, Is.EqualTo(Board.Portal));
            Assert.That(s.GetUnit(br).Health, Is.EqualTo(Catalog.PortalBearer.Health));
        }

        [Test]
        public void W01_U42_TheAssassinNeverLandsOnThePortal()
        {
            var b = new TestBoard();
            int a = b.Unit(UnitClass.Assassin, A, H(3, 0));
            b.Unit(UnitClass.Archer, A, H(0, -1)); // blocks the other nearest cell and gives sight of the target
            b.Unit(UnitClass.Guardian, B, H(-1, 0));
            var s = b.Build();
            Assert.That(Combat.LandingCell(s, s.GetUnit(a), H(-1, 0)), Is.EqualTo(H(-1, 1)));
            Engine.Apply(s, new AttackCommand(A, a, H(-1, 0)));
            Assert.That(s.GetUnit(a).Pos, Is.EqualTo(H(-1, 1)));
        }

        [Test]
        public void W01_C15_T07_C30_NoTeleportDeployOrTrapOnThePortal()
        {
            var b = new TestBoard().Mana(A, 6);
            int u = b.Unit(UnitClass.Archer, A, H(1, 0));
            int tele = b.Hand(A, "C-15");
            int trap = b.Hand(A, "C-20");
            int card = b.Hand(A, "U-03-Forest");
            var s = b.Build();
            Assert.Throws<IllegalCommandException>(() => Engine.Apply(s, new PlayCardCommand(A, tele, H(1, 0), Board.Portal)));
            Assert.Throws<IllegalCommandException>(() => Engine.Apply(s, new PlayCardCommand(A, trap, Board.Portal)));
            Assert.Throws<IllegalCommandException>(() => Engine.Apply(s, new DeployCommand(A, card, Board.Portal)));
        }

        [Test]
        public void W01_P01_C21_HomeZoneReturnsNeverReachThePortal()
        {
            // P-01 and the Mirror Trap pick home-zone cells only; the Portal is in neither home zone.
            Assert.That(Board.IsHomeZone(Board.Portal, A), Is.False);
            Assert.That(Board.IsHomeZone(Board.Portal, B), Is.False);
        }
    }
}
