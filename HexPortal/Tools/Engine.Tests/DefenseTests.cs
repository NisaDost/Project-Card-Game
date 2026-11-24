using System.Collections.Generic;
using System.Linq;
using HexPortal.Core;
using HexPortal.Core.Data;
using NUnit.Framework;

namespace HexPortal.Tests
{
    // GDD §3.3 off-turn defense: tower shot (U-27), overwatch (U-28), trigger order (U-29).
    // Most scenarios put B's tower at (2,-2); its range 1–2 covers (0,-1), (0,-2), (1,-1), (1,-2), ...
    public class DefenseTests
    {
        static readonly PlayerId A = PlayerId.A, B = PlayerId.B;
        static readonly Hex TowerB = new Hex(2, -2);
        static Hex H(int q, int r) => new Hex(q, r);
        static UnitDef Def(UnitClass c) => Unit.DefOf(c);
        static int Hp(UnitClass c) => Def(c).Health; // v3.1 full Health

        // ---------- U-27 tower shot ----------

        [Test]
        public void U27_TowerShootsEnemyEndingMoveInRange()
        {
            var b = new TestBoard().Tower(B, TowerB);
            int g = b.Unit(UnitClass.Guardian, A, H(-1, 0)); // distance 3
            var s = b.Build();
            var ev = Engine.Apply(s, new MoveCommand(A, g, H(0, -1))); // distance 2
            Assert.That(s.GetUnit(g).Health, Is.EqualTo(Hp(UnitClass.Guardian) - Catalog.Tower.Attack));
            var shot = ev.OfType<TowerShot>().Single();
            Assert.That(shot.Owner, Is.EqualTo(B));
            Assert.That(shot.TargetUnitId, Is.EqualTo(g));
            var dmg = ev.OfType<DamageDealt>().Single();
            Assert.That(dmg.Kind, Is.EqualTo(DamageKind.TowerShot));
            Assert.That(dmg.SourceUnitId, Is.EqualTo(DamageDealt.Tower));
            Assert.That(s.IsTowerShotAvailable(B), Is.False);
            Assert.That(ev[0], Is.InstanceOf<UnitMoved>());
        }

        [Test]
        public void U27_TowerShootsEnemyAttackingFromRange()
        {
            var b = new TestBoard().Tower(B, TowerB);
            int a = b.Unit(UnitClass.Archer, A, H(0, -1)); // distance 2 from the tower
            int g = b.Unit(UnitClass.Guardian, B, H(-1, -1));
            var s = b.Build();
            var ev = Engine.Apply(s, new AttackCommand(A, a, H(-1, -1)));
            Assert.That(s.GetUnit(g).Health, Is.EqualTo(Hp(UnitClass.Guardian) - Def(UnitClass.Archer).Attack));
            Assert.That(s.GetUnit(a).Health, Is.EqualTo(Hp(UnitClass.Archer) - Catalog.Tower.Attack));
            var kinds = ev.OfType<DamageDealt>().Select(d => d.Kind).ToList();
            Assert.That(kinds, Is.EqualTo(new[] { DamageKind.Attack, DamageKind.TowerShot }));
        }

        [Test]
        public void U27_AtMostOncePerOpponentTurn()
        {
            var b = new TestBoard().Tower(B, TowerB);
            int g1 = b.Unit(UnitClass.Guardian, A, H(-1, 0));
            int g2 = b.Unit(UnitClass.Guardian, A, H(-1, -1));
            var s = b.Build();
            Engine.Apply(s, new MoveCommand(A, g1, H(0, -1)));
            var ev = Engine.Apply(s, new MoveCommand(A, g2, H(0, -2)));
            Assert.That(ev.OfType<TowerShot>(), Is.Empty);
            Assert.That(s.GetUnit(g2).Health, Is.EqualTo(Hp(UnitClass.Guardian)));

            Engine.Apply(s, new EndTurnCommand(A));
            Engine.Apply(s, new EndTurnCommand(B));
            Assert.That(s.IsTowerShotAvailable(B), Is.True); // reset at the start of A's turn
            ev = Engine.Apply(s, new MoveCommand(A, g2, H(1, -2)));
            Assert.That(ev.OfType<TowerShot>().Count(), Is.EqualTo(1));
            Assert.That(s.GetUnit(g2).Health, Is.EqualTo(Hp(UnitClass.Guardian) - Catalog.Tower.Attack));
        }

        [Test]
        public void U27_InvalidTargetKeepsShot()
        {
            // Covered: an Archer ends its move in range next to its Guardian, which the tower sees (V-11).
            var b = new TestBoard().Tower(B, TowerB);
            int g = b.Unit(UnitClass.Guardian, A, H(1, -1));
            int a = b.Unit(UnitClass.Archer, A, H(-2, 0));
            var s = b.Build();
            Assert.That(Visibility.VisibleCells(s, B).Contains(H(1, -1)), Is.True);
            var ev = Engine.Apply(s, new MoveCommand(A, a, H(0, -1)));
            Assert.That(ev.OfType<TowerShot>(), Is.Empty);
            Assert.That(s.GetUnit(a).Health, Is.EqualTo(Hp(UnitClass.Archer)));
            Assert.That(s.IsTowerShotAvailable(B), Is.True);

            // The kept shot fires at the next valid trigger (Guardians are never covered).
            ev = Engine.Apply(s, new MoveCommand(A, g, H(1, -2)));
            Assert.That(ev.OfType<TowerShot>().Single().TargetUnitId, Is.EqualTo(g));

            // Not Visible to the tower owner: never a valid shot target. With the current Catalog the tower's
            // Sight equals its MaxRange, so this is checked through the explicit-visibility overload.
            Assert.That(Catalog.Tower.MaxRange, Is.LessThanOrEqualTo(Catalog.Tower.Sight));
            var b2 = new TestBoard().Tower(B, TowerB);
            b2.Unit(UnitClass.Archer, A, H(0, -1));
            var s2 = b2.Build();
            var none = new HashSet<Hex>();
            var all = new HashSet<Hex>(Board.Cells);
            Assert.That(Combat.IsValidTarget(s2, B, H(0, -1), none), Is.False);
            Assert.That(Combat.IsValidTarget(s2, B, H(0, -1), all), Is.True);
        }

        [Test]
        public void U27_DamageIsTheTowerAttack_NoBiome()
        {
            // The target stands on its own biome and the tower cell is Forest: the shot is still Tower.Attack.
            var b = new TestBoard().Tower(B, TowerB);
            int r = b.Unit(UnitClass.Rider, A, H(-1, 0), Biome.Forest);
            var s = b.Build();
            var ev = Engine.Apply(s, new MoveCommand(A, r, H(1, -1)));
            Assert.That(ev.OfType<DamageDealt>().Single().Amount, Is.EqualTo(Catalog.Tower.Attack));
            Assert.That(Catalog.Tower.Attack, Is.EqualTo(30)); // v3.4
            Assert.That(s.GetUnit(r).Health, Is.EqualTo(Hp(UnitClass.Rider) - Catalog.Tower.Attack));
        }

        [Test]
        public void U27_PassThroughDoesNotTrigger()
        {
            // B's tower at (1,-5). The board corner (0,-7) has 3 exits; a rock closes (-1,-6), so both remaining exits
            // (1,-7) and (0,-6) are in range and every path passes through the tower's range.
            var tower = H(1, -5);
            var corner = H(0, -7);
            var b = new TestBoard().Tower(B, tower).Rock(H(-1, -6));
            int r = b.Unit(UnitClass.Rider, A, corner);
            var s = b.Build();
            Assert.That(Hex.Distance(corner, tower), Is.EqualTo(3));
            var exits = Enumerable.Range(0, 6).Select(corner.Neighbor).Where(h => Board.IsOnBoard(h) && h != H(-1, -6)).ToList();
            Assert.That(exits, Is.EquivalentTo(new[] { H(1, -7), H(0, -6) }));
            foreach (var e in exits) Assert.That(Hex.Distance(e, tower), Is.EqualTo(2));
            var dest = H(-2, -4);
            Assert.That(Hex.Distance(dest, corner), Is.EqualTo(3));
            Assert.That(Hex.Distance(dest, tower), Is.EqualTo(3));

            var ev = Engine.Apply(s, new MoveCommand(A, r, dest));
            Assert.That(ev.OfType<TowerShot>(), Is.Empty);
            Assert.That(s.IsTowerShotAvailable(B), Is.True);
        }

        // ---------- U-28 overwatch ----------

        [Test]
        public void U28_OverwatchCostsActionAndEnergy()
        {
            var b = new TestBoard();
            int a = b.Unit(UnitClass.Archer, A, H(0, 0));
            b.Unit(UnitClass.Guardian, B, H(1, 0));
            var s = b.Build();
            Assert.That(Engine.GetLegalCommands(s, A), Does.Contain(new OverwatchCommand(A, a)));
            var ev = Engine.Apply(s, new OverwatchCommand(A, a));
            Assert.That(ev.OfType<OverwatchSet>().Single().UnitId, Is.EqualTo(a));
            Assert.That(s.GetEnergy(A), Is.EqualTo(Catalog.EnergyPerTurn - Catalog.EnergyPerAction));
            var u = s.GetUnit(a);
            Assert.That(u.OnOverwatch, Is.True);
            Assert.That(u.ActedThisTurn, Is.True);
            s.SetMana(A, 0); // v4.0: no torch (V-12) or Market refresh (D-05) in the list
            Assert.That(Engine.GetLegalCommands(s, A), Is.EqualTo(new ICommand[] { new EndTurnCommand(A) }));
            Assert.Throws<IllegalCommandException>(() => Engine.Apply(s, new AttackCommand(A, a, H(1, 0))));
        }

        [Test]
        public void U28_FiresOnFirstTriggerInRange()
        {
            var b = new TestBoard();
            int ow = b.Unit(UnitClass.Archer, B, H(0, -2));
            b.U(ow).OnOverwatch = true;
            int g1 = b.Unit(UnitClass.Guardian, A, H(-2, 1));
            int g2 = b.Unit(UnitClass.Guardian, A, H(1, 0));
            int g3 = b.Unit(UnitClass.Guardian, A, H(-1, 0));
            var s = b.Build();

            var ev = Engine.Apply(s, new MoveCommand(A, g1, H(-1, 1))); // not on the Archer's lines
            Assert.That(ev.OfType<OverwatchFired>(), Is.Empty);

            ev = Engine.Apply(s, new MoveCommand(A, g2, H(0, 1))); // line (0,+1), k = 3
            var fired = ev.OfType<OverwatchFired>().Single();
            Assert.That(fired.UnitId, Is.EqualTo(ow));
            Assert.That(fired.TargetUnitId, Is.EqualTo(g2));
            Assert.That(s.GetUnit(g2).Health, Is.EqualTo(Hp(UnitClass.Guardian) - Def(UnitClass.Archer).Attack));
            Assert.That(ev.OfType<DamageDealt>().Single().Kind, Is.EqualTo(DamageKind.Overwatch));
            Assert.That(s.GetUnit(ow).OnOverwatch, Is.False);

            ev = Engine.Apply(s, new MoveCommand(A, g3, H(0, -1))); // in line, but overwatch is spent (W-01 v4.5: not the Portal)
            Assert.That(ev.OfType<OverwatchFired>(), Is.Empty);
            Assert.That(s.GetUnit(g3).Health, Is.EqualTo(Hp(UnitClass.Guardian)));
        }

        [Test]
        public void U28_EndsAfterFiringOrOpponentTurnEnd()
        {
            // Fires -> ends (also covered above). Here: never triggered -> ends when A's turn ends.
            var b = new TestBoard().Active(B);
            int ow = b.Unit(UnitClass.Archer, B, H(0, -2));
            int g = b.Unit(UnitClass.Guardian, A, H(-2, 1));
            var s = b.Build();
            Engine.Apply(s, new OverwatchCommand(B, ow));
            Engine.Apply(s, new EndTurnCommand(B));
            Assert.That(s.GetUnit(ow).OnOverwatch, Is.True); // lasts through A's turn
            Engine.Apply(s, new MoveCommand(A, g, H(-1, 1)));
            Assert.That(s.GetUnit(ow).OnOverwatch, Is.True);
            var ev = Engine.Apply(s, new EndTurnCommand(A));
            Assert.That(s.GetUnit(ow).OnOverwatch, Is.False);
            Assert.That(ev.OfType<OverwatchEnded>().Single().UnitId, Is.EqualTo(ow));
        }

        [Test]
        public void U28_MageOverwatchSplashes()
        {
            var b = new TestBoard();
            int mage = b.Unit(UnitClass.Mage, B, H(0, -2));
            b.U(mage).OnOverwatch = true;
            int ally = b.Unit(UnitClass.Archer, B, H(-1, 0)); // next to the target, same side as the Mage
            int g = b.Unit(UnitClass.PortalBearer, A, H(0, 1)); // W-01 v4.5: only a Bearer can stop on the Portal
            int near = b.Unit(UnitClass.Archer, A, H(1, 0));
            var s = b.Build();
            var ev = Engine.Apply(s, new MoveCommand(A, g, H(0, 0)));
            Assert.That(s.GetUnit(g).Health, Is.EqualTo(Hp(UnitClass.PortalBearer) - Def(UnitClass.Mage).Attack));
            Assert.That(s.GetUnit(near).Health, Is.EqualTo(Hp(UnitClass.Archer) - Catalog.MageSplashDamage));
            Assert.That(s.GetUnit(ally).Health, Is.EqualTo(Hp(UnitClass.Archer)));
            Assert.That(ev.OfType<DamageDealt>().Select(d => d.Kind),
                Is.EqualTo(new[] { DamageKind.Overwatch, DamageKind.Splash }));
        }

        [Test]
        public void U28_OverwatchRespectsCover()
        {
            var b = new TestBoard();
            int ow = b.Unit(UnitClass.Archer, B, H(0, -2));
            b.U(ow).OnOverwatch = true;
            int g = b.Unit(UnitClass.Guardian, A, H(1, 0));
            int a = b.Unit(UnitClass.PortalBearer, A, H(-1, 1)); // W-01 v4.5: only a Bearer can stop on the Portal
            var s = b.Build();
            var ev = Engine.Apply(s, new MoveCommand(A, a, H(0, 0))); // in line, next to its Guardian
            Assert.That(ev.OfType<OverwatchFired>(), Is.Empty);
            Assert.That(s.GetUnit(ow).OnOverwatch, Is.True);

            ev = Engine.Apply(s, new MoveCommand(A, g, H(0, 1))); // Guardian itself is never covered
            Assert.That(ev.OfType<OverwatchFired>().Single().TargetUnitId, Is.EqualTo(g));
        }

        [Test]
        public void U27_HiddenGuardianDoesNotBlockTowerShot()
        {
            // A's Guardian at (-1,-1) is 3 from B's tower (Sight 2) and B has no units: hidden from B.
            var b = new TestBoard().Tower(B, TowerB);
            b.Unit(UnitClass.Guardian, A, H(-1, -1));
            int m = b.Unit(UnitClass.Mage, A, H(-2, 1));
            var s = b.Build();
            Assert.That(Visibility.VisibleCells(s, B).Contains(H(-1, -1)), Is.False);
            var ev = Engine.Apply(s, new MoveCommand(A, m, H(0, -1))); // in range, next to the hidden Guardian
            Assert.That(ev.OfType<TowerShot>().Single().TargetUnitId, Is.EqualTo(m));
            Assert.That(s.GetUnit(m).Health, Is.EqualTo(Hp(UnitClass.Mage) - Catalog.Tower.Attack));

            // Control: when a unit of B sees the Guardian, the same move is covered.
            var b2 = new TestBoard().Tower(B, TowerB);
            b2.Unit(UnitClass.Guardian, A, H(-1, -1));
            b2.Unit(UnitClass.Healer, B, H(0, -3)); // sees (-1,-1) at distance 2
            int m2 = b2.Unit(UnitClass.Mage, A, H(-2, 1));
            var s2 = b2.Build();
            Assert.That(Engine.Apply(s2, new MoveCommand(A, m2, H(0, -1))).OfType<TowerShot>(), Is.Empty);
            Assert.That(s2.IsTowerShotAvailable(B), Is.True);
        }

        /// <summary>T-05 (v3.2): a move-attack resolves the arrival triggers first and its attack is a normal attack trigger.
        /// The arrival is covered (B sees the Guardian through its Healer); the attack kills that Healer, the cover is gone
        /// and the tower fires on the attack trigger.</summary>
        [Test]
        public void T05_U27_MoveAttack_ArrivalThenAttackTrigger()
        {
            var b = new TestBoard().Tower(B, TowerB).Biome(H(0, -1), Biome.Desert); // v3.4: the own-biome tie-break picks (0,-1) over (-2,-1)
            b.Unit(UnitClass.Guardian, A, H(-1, -1));
            int healer = b.Unit(UnitClass.Healer, B, H(0, -3), health: 1); // sees (-1,-1) at distance 2
            int m = b.Unit(UnitClass.Mage, A, H(-2, 1));
            var s = b.Build();
            var ev = Engine.Apply(s, new MoveAttackCommand(A, m, H(0, -1), H(0, -3)));
            Assert.That(s.GetUnit(healer), Is.Null);
            var kinds = ev.Where(e => e is UnitMoved || e is DamageDealt || e is TowerShot).Select(e => e.GetType().Name).ToList();
            Assert.That(kinds, Is.EqualTo(new[] { "UnitMoved", "DamageDealt", "TowerShot", "DamageDealt" }));
            Assert.That(ev.OfType<TowerShot>().Single().TargetUnitId, Is.EqualTo(m));
            Assert.That(s.GetUnit(m).Health, Is.EqualTo(Hp(UnitClass.Mage) - Catalog.Tower.Attack));
        }

        /// <summary>T-05 (v3.2, PM S1): the target is locked at command time. A Guardian next to the target that the unit
        /// only sees from the approach cell (U-11 cover from the arrival on) does not cancel the attack.</summary>
        [Test]
        public void T05_U11_MoveAttack_NewlySeenGuardianDoesNotCancelTheLockedTarget()
        {
            var b = new TestBoard();
            int m = b.Unit(UnitClass.Rider, A, H(-3, 0));            // v3.4: a Rider (sight 3); the Portal is always Visible (V-06)
            int target = b.Unit(UnitClass.PortalBearer, B, Board.Portal); // v4.5: only a Bearer stands on the Portal
            b.Unit(UnitClass.Guardian, B, H(1, 0));                  // next to the target, hidden from A now
            var s = b.Build();
            Assert.That(Visibility.VisibleCells(s, A).Contains(H(1, 0)), Is.False);
            var cmd = new MoveAttackCommand(A, m, H(-1, 0), Board.Portal); // the only path-2 approach next to the Portal
            Assert.That(Engine.GetLegalCommands(s, A), Does.Contain(cmd));
            Engine.Apply(s, cmd);
            Assert.That(Visibility.VisibleCells(s, A).Contains(H(1, 0)), Is.True); // seen after the arrival: cover now
            Assert.That(s.GetUnit(target).Health, Is.EqualTo(Hp(UnitClass.PortalBearer) - Def(UnitClass.Rider).Attack - Catalog.RiderChargeBonus));
        }

        /// <summary>T-05 (v3.2): if the arrival kills the unit (tower shot), the attack does not happen; the 2 Energy is spent.</summary>
        [Test]
        public void T05_MoveAttack_CancelledWhenTheArrivalShotKills_EnergySpent()
        {
            var b = new TestBoard().Tower(B, TowerB).Biome(H(0, -1), Biome.Desert); // v3.4: the own-biome tie-break picks (0,-1)
            int m = b.Unit(UnitClass.Mage, A, H(-1, 0), health: Catalog.Tower.Attack);
            int target = b.Unit(UnitClass.Guardian, B, H(0, -2));
            var s = b.Build();
            var ev = Engine.Apply(s, new MoveAttackCommand(A, m, H(0, -1), H(0, -2)));
            Assert.That(s.GetUnit(m), Is.Null);
            Assert.That(ev.OfType<DamageDealt>().Single().Kind, Is.EqualTo(DamageKind.TowerShot));
            Assert.That(s.GetUnit(target).Health, Is.EqualTo(Hp(UnitClass.Guardian)));
            Assert.That(s.GetEnergy(A), Is.EqualTo(Catalog.EnergyPerTurn - Catalog.MoveAttackEnergy));
        }

        /// <summary>Same with an overwatch shot on arrival.</summary>
        [Test]
        public void T05_U28_MoveAttack_CancelledWhenTheOverwatchShotKills()
        {
            var b = new TestBoard().Biome(H(0, 1), Biome.Desert); // v3.4: the own-biome tie-break picks (0,1) over (2,0)
            int ow = b.Unit(UnitClass.Archer, B, H(0, -2));
            b.U(ow).OnOverwatch = true;
            int g = b.Unit(UnitClass.Guardian, A, H(1, 1), health: Def(UnitClass.Archer).Attack);
            int target = b.Unit(UnitClass.Healer, B, H(1, 0));
            var s = b.Build();
            var ev = Engine.Apply(s, new MoveAttackCommand(A, g, H(0, 1), H(1, 0))); // (0,1): the Archer's line at k = 3
            Assert.That(ev.OfType<OverwatchFired>().Count(), Is.EqualTo(1));
            Assert.That(s.GetUnit(g), Is.Null);
            Assert.That(s.GetUnit(target).Health, Is.EqualTo(Hp(UnitClass.Healer)));
            Assert.That(s.GetEnergy(A), Is.EqualTo(Catalog.EnergyPerTurn - Catalog.MoveAttackEnergy));
        }

        [Test]
        public void U28_HiddenGuardianDoesNotBlockOverwatch()
        {
            // B's overwatching Archer at (0,-2) (Sight 3) cannot see A's Guardian at (1,1) (distance 4).
            var b = new TestBoard();
            int ow = b.Unit(UnitClass.Archer, B, H(0, -2));
            b.U(ow).OnOverwatch = true;
            b.Unit(UnitClass.Guardian, A, H(1, 1));
            int m = b.Unit(UnitClass.Mage, A, H(-1, 2));
            var s = b.Build();
            Assert.That(Visibility.VisibleCells(s, B).Contains(H(1, 1)), Is.False);
            var ev = Engine.Apply(s, new MoveCommand(A, m, H(0, 1))); // on the Archer's line at k = 3
            Assert.That(ev.OfType<OverwatchFired>().Single().TargetUnitId, Is.EqualTo(m));

            // Control: when B sees the Guardian, the same move is covered and the overwatch stays.
            var b2 = new TestBoard();
            int ow2 = b2.Unit(UnitClass.Archer, B, H(0, -2));
            b2.U(ow2).OnOverwatch = true;
            b2.Unit(UnitClass.Healer, B, H(1, -1)); // sees (1,1) at distance 2
            b2.Unit(UnitClass.Guardian, A, H(1, 1));
            int m2 = b2.Unit(UnitClass.Mage, A, H(-1, 2));
            var s2 = b2.Build();
            Assert.That(Engine.Apply(s2, new MoveCommand(A, m2, H(0, 1))).OfType<OverwatchFired>(), Is.Empty);
            Assert.That(s2.GetUnit(ow2).OnOverwatch, Is.True);
        }

        // ---------- U-29 order ----------

        [Test]
        public void U29_TowerFiresBeforeOverwatch_ThenByUnitId()
        {
            var b = new TestBoard().Tower(B, TowerB);
            int g = b.Unit(UnitClass.Guardian, A, H(0, -1));
            int bg = b.Unit(UnitClass.Guardian, B, H(2, -1)); // lower id, later in board order
            int bh = b.Unit(UnitClass.Healer, B, H(1, -2));
            b.U(bg).OnOverwatch = true;
            b.U(bh).OnOverwatch = true;
            var s = b.Build();
            var ev = Engine.Apply(s, new MoveCommand(A, g, H(1, -1)));

            var shooters = ev.Where(e => e is TowerShot || e is OverwatchFired)
                .Select(e => e is OverwatchFired f ? f.UnitId : -1).ToList();
            Assert.That(shooters, Is.EqualTo(new[] { -1, bg, bh }));
            int expected = Hp(UnitClass.Guardian) - Catalog.Tower.Attack - Def(UnitClass.Guardian).Attack - Def(UnitClass.Healer).Attack;
            Assert.That(s.GetUnit(g).Health, Is.EqualTo(expected));
        }

        [Test]
        public void U29_TargetDiesRemainingOverwatchStays()
        {
            var b = new TestBoard().Tower(B, TowerB);
            int g = b.Unit(UnitClass.Guardian, A, H(0, -1), health: 2);
            int bg = b.Unit(UnitClass.Guardian, B, H(2, -1));
            int bh = b.Unit(UnitClass.Healer, B, H(1, -2));
            b.U(bg).OnOverwatch = true;
            b.U(bh).OnOverwatch = true;
            var s = b.Build();
            var ev = Engine.Apply(s, new MoveCommand(A, g, H(1, -1)));
            Assert.That(s.GetUnit(g), Is.Null);
            Assert.That(ev.OfType<OverwatchFired>(), Is.Empty);
            Assert.That(s.GetUnit(bg).OnOverwatch && s.GetUnit(bh).OnOverwatch, Is.True);

            // Without the tower: the first overwatcher kills, the second stays on overwatch.
            var b2 = new TestBoard().Tower(B, TowerB);
            int g2 = b2.Unit(UnitClass.Guardian, A, H(0, -1), health: 2);
            int bg2 = b2.Unit(UnitClass.Guardian, B, H(2, -1));
            int bh2 = b2.Unit(UnitClass.Healer, B, H(1, -2));
            b2.U(bg2).OnOverwatch = true;
            b2.U(bh2).OnOverwatch = true;
            var s2 = b2.Build();
            s2.SetTowerShotAvailable(B, false);
            ev = Engine.Apply(s2, new MoveCommand(A, g2, H(1, -1)));
            Assert.That(s2.GetUnit(g2), Is.Null);
            Assert.That(ev.OfType<OverwatchFired>().Single().UnitId, Is.EqualTo(bg2));
            Assert.That(s2.GetUnit(bg2).OnOverwatch, Is.False);
            Assert.That(s2.GetUnit(bh2).OnOverwatch, Is.True);
        }

        [Test]
        public void U29_AttackTriggeredShotsResolveAfterAttack()
        {
            var b = new TestBoard().Tower(B, TowerB);
            // In tower range; wounded so that the tower shot and the overwatch together kill it (U-30).
            int m = b.Unit(UnitClass.Mage, A, H(0, -1), health: Catalog.Tower.Attack + Def(UnitClass.Healer).Attack);
            int target = b.Unit(UnitClass.Archer, B, H(0, -3), health: 2);       // killed by the attack
            int splashed = b.Unit(UnitClass.Healer, B, H(1, -3), health: 1);     // killed by the splash
            int shooter = b.Unit(UnitClass.Healer, B, H(-1, -1));                // alive, adjacent to the Mage
            foreach (var id in new[] { target, splashed, shooter }) b.U(id).OnOverwatch = true;
            var s = b.Build();

            var ev = Engine.Apply(s, new AttackCommand(A, m, H(0, -3)));
            var seq = ev.Where(e => !(e is UnitMoved)).Select(e =>
                e is DamageDealt d ? "Damage:" + d.Kind :
                e is UnitDied u ? "Died:" + u.UnitId :
                e is TowerShot ? "TowerShot" :
                e is OverwatchFired f ? "Fired:" + f.UnitId : e.GetType().Name).ToList();
            Assert.That(seq, Is.EqualTo(new[]
            {
                "Damage:Attack", "Died:" + target, "Damage:Splash", "Died:" + splashed,
                "TowerShot", "Damage:TowerShot", "Fired:" + shooter, "Damage:Overwatch", "Died:" + m,
            }));
            Assert.That(s.GetUnit(m), Is.Null);
        }
    }
}
