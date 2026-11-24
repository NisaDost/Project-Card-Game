using System.Linq;
using HexPortal.Core;
using HexPortal.Core.Data;
using NUnit.Framework;

namespace HexPortal.Tests
{
    // GDD v4.0 reviewer clarifications: C-18 push vs Flyer, U-42 overwatch, leak pins, thin U-40/U-41 tests.
    public class ReviewFixTests
    {
        static readonly PlayerId A = PlayerId.A, B = PlayerId.B;
        static Hex H(int q, int r) => new Hex(q, r);
        static int Hp(UnitClass c) => Unit.DefOf(c).Health;
        static System.Collections.Generic.List<GameEvent> End(GameState s) => Engine.Apply(s, new EndTurnCommand(s.ActivePlayer));

        // A pushes the enemy on (1,0) in direction 0 (+q): (2,0), then (3,0).
        static TestBoard PushBoard()
        {
            var b = new TestBoard().Mana(A, 1);
            b.Unit(UnitClass.Guardian, A, H(0, 1));
            return b;
        }

        [Test]
        public void C18_U43_APushedFlyerGoesOverRiverAndLava()
        {
            var b = PushBoard().River(H(2, 0)).Lava(H(3, 0));
            int f = b.Unit(UnitClass.Flyer, B, H(1, 0));
            int push = b.Hand(A, "C-18");
            var s = b.Build();
            var ev = Engine.Apply(s, new PlayCardCommand(A, push, H(1, 0), 0));
            Assert.That(s.GetUnit(f).Pos, Is.EqualTo(H(3, 0)));
            Assert.That(ev.OfType<DamageDealt>(), Is.Empty, "no collision, Lava does not hurt a Flyer");
        }

        [Test]
        public void C18_U43_APushedFlyerStopsAtAMountainWithCollisionDamage()
        {
            var b = PushBoard().River(H(2, 0)).Mountain(H(3, 0));
            int f = b.Unit(UnitClass.Flyer, B, H(1, 0));
            int push = b.Hand(A, "C-18");
            var s = b.Build();
            Engine.Apply(s, new PlayCardCommand(A, push, H(1, 0), 0));
            Assert.That(s.GetUnit(f).Pos, Is.EqualTo(H(2, 0)), "over the River, stopped by the Mountain");
            Assert.That(s.GetUnit(f).Health, Is.EqualTo(Hp(UnitClass.Flyer) - Catalog.PushCollisionDamage));
        }

        [Test]
        public void C18_U43_APushedGroundUnitPassesUnderAFlyer()
        {
            var b = PushBoard();
            int g = b.Unit(UnitClass.Guardian, B, H(1, 0));
            b.Unit(UnitClass.Flyer, B, H(2, 0));
            int push = b.Hand(A, "C-18");
            var s = b.Build();
            var ev = Engine.Apply(s, new PlayCardCommand(A, push, H(1, 0), 0));
            Assert.That(s.GetUnit(g).Pos, Is.EqualTo(H(3, 0)));
            Assert.That(ev.OfType<DamageDealt>(), Is.Empty);
        }

        [Test]
        public void C18_U43_V11_AGroundUnitWhoseLastCellHoldsAHiddenFlyerStopsBeforeIt_FlyerStaysHidden()
        {
            var b = PushBoard();
            int g = b.Unit(UnitClass.Guardian, B, H(1, 0));
            int f = b.Unit(UnitClass.Flyer, B, H(3, 0)); // 3 from A's Guardian (Sight 2): hidden to A
            int push = b.Hand(A, "C-18");
            var s = b.Build();
            Assert.That(Visibility.VisibleCells(s, A), Does.Not.Contain(H(3, 0)));
            var ev = Engine.Apply(s, new PlayCardCommand(A, push, H(1, 0), 0));
            Assert.That(s.GetUnit(g).Pos, Is.EqualTo(H(2, 0)), "one cell before the Flyer (physical collision, V-11)");
            Assert.That(s.GetUnit(g).Health, Is.EqualTo(Hp(UnitClass.Guardian) - Catalog.PushCollisionDamage));
            Assert.That(PlayerView.For(s, A).EnemyUnits.Any(u => u.Id == f), Is.False);
            foreach (var e in EventFilter.For(ev, A))
            {
                Assert.That(e is UnitMoved m && m.UnitId == f, Is.False);
                Assert.That(e is DamageDealt d && d.TargetUnitId == f, Is.False);
            }
        }

        [Test]
        public void U42_AnAssassinOnOverwatchDoesNotLeap_OnlyAdjacentTargets()
        {
            var b = new TestBoard().Energy(A, 1);
            int a = b.Unit(UnitClass.Assassin, A, H(0, 2));
            int far = b.Unit(UnitClass.PortalBearer, B, H(0, -1));  // will stop at distance 2 (W-01 v4.5: on the Portal, so a Bearer)
            int near = b.Unit(UnitClass.Healer, B, H(2, 0));  // will stop next to it
            var s = b.Build();
            Engine.Apply(s, new OverwatchCommand(A, a));
            End(s);
            var ev = Engine.Apply(s, new MoveCommand(B, far, H(0, 0)));
            Assert.That(ev.OfType<OverwatchFired>(), Is.Empty, "distance 2: no leap on overwatch");
            Assert.That(s.GetUnit(a).OnOverwatch, Is.True);
            ev = Engine.Apply(s, new MoveCommand(B, near, H(1, 1)));
            Assert.That(ev.OfType<OverwatchFired>().Single().UnitId, Is.EqualTo(a));
            Assert.That(s.GetUnit(a).Pos, Is.EqualTo(H(0, 2)));
        }

        [Test]
        public void U42_Leak_TheDefenderSeesTheLandingOfTheRevealedAssassinOnly()
        {
            var b = new TestBoard();
            int a = b.Unit(UnitClass.Assassin, A, H(0, 0));
            int hidden = b.Unit(UnitClass.Healer, A, H(-2, 4)); // far from B's units
            b.Unit(UnitClass.Guardian, B, H(3, 0));
            var s = b.Build();
            var ev = Engine.Apply(s, new AttackCommand(A, a, H(3, 0)));
            var forB = EventFilter.For(ev, B);
            Assert.That(forB.OfType<UnitMoved>().Single(m => m.UnitId == a).To, Is.EqualTo(H(2, 0)));
            var viewB = PlayerView.For(s, B);
            Assert.That(viewB.EnemyUnits.Single(u => u.Id == a).Pos, Is.EqualTo(H(2, 0)), "V-08: revealed where it landed");
            Assert.That(viewB.EnemyUnits.Any(u => u.Id == hidden), Is.False);
            Assert.That(forB.OfType<UnitMoved>().Any(m => m.UnitId == hidden), Is.False);
        }

        [Test]
        public void V12_Leak_TheOwnerIsToldItsTorchWentOut_AcceptedInference()
        {
            var b = new TestBoard().Mana(A, 1);
            int g = b.Unit(UnitClass.Guardian, A, H(0, 1));
            int archer = b.Unit(UnitClass.Archer, B, H(0, -1));
            var s = b.Build();
            Engine.Apply(s, new PlaceTorchCommand(A, g));
            Engine.Apply(s, new MoveCommand(A, g, H(0, 2)));
            End(s);
            var ev = Engine.Apply(s, new MoveCommand(B, archer, H(0, 1)));
            // GDD v4.0: the owner learns that an enemy stood on the torch cell (accepted inference).
            var x = EventFilter.For(ev, A).OfType<TorchExtinguished>().Single();
            Assert.That((x.Owner, x.Cell, x.Reason), Is.EqualTo((A, H(0, 1), TorchEndReason.EnemyStood)));
        }

        [Test]
        public void U40_ANonGathererGetsNoResourceBonus_ButStillCountsForQuests()
        {
            var b = new TestBoard().Round(3).Rune(H(-1, 2)).Rune(H(1, 1)).Wellspring(H(-2, 3)).Quests(A, "Q-11", "Q-12", "Q-13");
            b.Unit(UnitClass.Guardian, A, H(-1, 2));
            b.Unit(UnitClass.Archer, A, H(1, 1));
            b.Unit(UnitClass.Healer, A, H(-2, 3));
            var s = b.Build();
            End(s);
            Assert.That(s.GetProgress(A).GetQuestStatus(0), Is.EqualTo(QuestStatus.Completed), "Q-11 with any units");
            End(s); // A's turn start, round 4
            Assert.That(s.GetMana(A), Is.EqualTo(System.Math.Min(s.Round, Catalog.ManaCap)));
            Assert.That(s.GetEnergy(A), Is.EqualTo(Catalog.EnergyPerTurn));
        }

        [Test]
        public void U41_U20_BiomeAndBuffBonusesAddToTheFiftyTowerDamage()
        {
            var b = new TestBoard(); // every cell is Forest
            int sg = b.Unit(UnitClass.Besieger, A, H(3, -5), Biome.Forest);
            b.Effect(sg, "C-10");
            var s = b.Build();
            Engine.Apply(s, new AttackCommand(A, sg, TestBoard.DefaultTowerB));
            int rage = Catalog.SupportCards.Single(c => c.Id == "C-10").Amount;
            Assert.That(s.GetTower(B).Health,
                Is.EqualTo(Catalog.Tower.Health - (Catalog.BesiegerTowerAttack + Catalog.BiomeAttackBonus + rage)));
        }
    }
}
