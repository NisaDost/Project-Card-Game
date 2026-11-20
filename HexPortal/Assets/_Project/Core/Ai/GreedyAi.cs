using System;
using System.Collections.Generic;
using HexPortal.Core.Data;

namespace HexPortal.Core
{
    /// <summary>AI-03.</summary>
    public enum AiLevel { Easy, Normal }

    /// <summary>One scored legal command (tests and tools). Score = evaluation after the command minus before it, in the
    /// belief state; EndTurn = 0.</summary>
    internal sealed class AiCandidate
    {
        public ICommand Command;
        public int Score;
        /// <summary>An attack that kills an enemy unit (AI-03 guard).</summary>
        public bool Lethal;
        /// <summary>A move onto the Portal while it is open for the AI (W-01, AI-03 guard).</summary>
        public bool PortalStep;
        public int Index;
        /// <summary>Seat-symmetric tie order (GreedyAi.TieKey), before the legal-list index.</summary>
        public long TieKey;
    }

    /// <summary>
    /// §13 greedy AI. AI-01: it sees only the PlayerView and the legal list the caller got from Engine.GetLegalCommands;
    /// it simulates on a BeliefState built from the view. Its Rng is its own (never the match Rng).
    /// AI-02: every legal command is applied once to a copy of the belief state and scored (AiWeights); the turn ends
    /// when nothing scores above ending it. AI-03: Normal takes the best; Easy picks uniformly among the best
    /// Catalog.AiEasyTopMoves. Neither ends the turn while a lethal attack or a step onto the open Portal is available.
    /// AI-04: setup (AiSetup). AI-06: the turn-start draw by expected card value.
    /// AI-05: one simulation per legal command (one ply). Never sends clock commands (it only returns legal-list members).
    /// </summary>
    public static class GreedyAi
    {
        /// <summary>A member of <paramref name="legal"/> (which must be the player's GetLegalCommands, non-empty).</summary>
        public static ICommand Choose(PlayerView view, IReadOnlyList<ICommand> legal, AiLevel level, Rng aiRng)
        {
            if (view == null) throw new ArgumentNullException(nameof(view));
            if (legal == null || legal.Count == 0) throw new ArgumentException("No legal command to choose from.", nameof(legal));
            if (aiRng == null) throw new ArgumentNullException(nameof(aiRng));
            if (view.Phase == GamePhase.Setup) return AiSetup.Choose(view, legal, level, aiRng);
            if (legal[0] is DrawCommand) return ChooseDraw(view, legal);

            var ranked = Rank(view, legal);
            bool guard = false;
            foreach (var c in ranked) guard |= c.Lethal || c.PortalStep;
            var pool = new List<AiCandidate>();
            foreach (var c in ranked)
                if (!(guard && c.Command is EndTurnCommand)) pool.Add(c);
            if (level == AiLevel.Normal) return pool[0].Command;
            return pool[aiRng.NextInt(Math.Min(Catalog.AiEasyTopMoves, pool.Count))].Command;
        }

        /// <summary>Every legal command scored, best first. Ties: EndTurn first (nothing beats it), then the seat-symmetric
        /// TieKey, then legal-list order.</summary>
        internal static List<AiCandidate> Rank(PlayerView view, IReadOnlyList<ICommand> legal)
        {
            var belief = BeliefState.From(view);
            var ctx = new Context(view, belief.Map);
            int before = Eval(belief, ctx);
            var list = new List<AiCandidate>();
            for (int i = 0; i < legal.Count; i++)
            {
                var c = legal[i];
                var cand = new AiCandidate { Command = c, Index = i, TieKey = TieKey(c, belief, ctx.Me) };
                list.Add(cand);
                if (c is EndTurnCommand) continue;
                var sim = belief.Clone();
                try
                {
                    Engine.Apply(sim, c);
                }
                catch (IllegalCommandException)
                {
                    cand.Score = int.MinValue / 2; // the belief reproduces the legal list (AiTests), so never expected
                    continue;
                }
                cand.Score = Eval(sim, ctx) - before;
                Hex? hit = c is AttackCommand a ? a.Target : c is MoveAttackCommand ma ? ma.Target : (Hex?)null;
                if (hit.HasValue)
                {
                    var target = belief.UnitAt(hit.Value);
                    cand.Lethal = target != null && target.Owner == ctx.Opp && sim.GetUnit(target.Id) == null;
                }
                cand.PortalStep = c is MoveCommand m && m.Dest == Board.Portal && ctx.PortalOpen
                    && belief.GetUnit(m.UnitId) != null && belief.GetUnit(m.UnitId).Class == UnitClass.PortalBearer; // W-01 v4.0
            }
            list.Sort((x, y) =>
            {
                if (x.Score != y.Score) return y.Score.CompareTo(x.Score);
                bool ex = x.Command is EndTurnCommand, ey = y.Command is EndTurnCommand;
                if (ex != ey) return ex ? -1 : 1;
                if (x.TieKey != y.TieKey) return x.TieKey.CompareTo(y.TieKey);
                return x.Index.CompareTo(y.Index);
            });
            return list;
        }

        /// <summary>Board.Cells index as the seat sees the board: B's view is rotated 180° (B-05), so equal scores break
        /// the same way for both seats.</summary>
        internal static int SeatIndex(PlayerId seat, Hex h) => Board.IndexOf(seat == PlayerId.A ? h : h.Mirror());

        static int SeatDirection(PlayerId seat, int dir) => seat == PlayerId.A ? dir : (dir + 3) % 6; // Mirror negates

        /// <summary>Tie order: command kind, then the acting unit's / target cell, then the destination, all in seat order.</summary>
        static long TieKey(ICommand c, GameState belief, PlayerId me)
        {
            int kind, primary = 0, secondary = 0, tertiary = 0;
            switch (c)
            {
                case MoveAttackCommand ma:
                    kind = 5;
                    primary = UnitCell(belief, ma.UnitId, me);
                    secondary = SeatIndex(me, ma.Target);
                    tertiary = SeatIndex(me, ma.Approach);
                    break;
                case MoveCommand m:
                    kind = 0;
                    primary = UnitCell(belief, m.UnitId, me);
                    secondary = SeatIndex(me, m.Dest);
                    break;
                case AttackCommand a:
                    kind = 1;
                    primary = UnitCell(belief, a.UnitId, me);
                    secondary = SeatIndex(me, a.Target);
                    break;
                case OverwatchCommand o:
                    kind = 2;
                    primary = UnitCell(belief, o.UnitId, me);
                    break;
                case DeployCommand d:
                    kind = 3;
                    primary = SeatIndex(me, d.Cell);
                    break;
                case PlayCardCommand p:
                    kind = 4;
                    primary = SeatIndex(me, p.Target);
                    secondary = p.Dest.HasValue ? SeatIndex(me, p.Dest.Value) : p.Direction >= 0 ? SeatDirection(me, p.Direction) : 0;
                    break;
                default:
                    kind = 6;
                    break;
            }
            return (((long)kind * 1000 + primary) * 1000 + secondary) * 1000 + tertiary;
        }

        static int UnitCell(GameState belief, int unitId, PlayerId me)
        {
            var u = belief.GetUnit(unitId);
            return u == null ? 0 : SeatIndex(me, u.Pos);
        }

        // ---------- Draw (T-04 step 4; T-11 and AI-06 pre-pick removed in v4.0) ----------

        /// <summary>The draw option with the highest card value; Blind = the expected value over the public pool counts.
        /// Ties: legal-list order.</summary>
        static ICommand ChooseDraw(PlayerView view, IReadOnlyList<ICommand> legal)
        {
            ICommand best = null;
            int bestValue = int.MinValue;
            // D-05 (v4.0): one paid refresh per turn when no Market card beats a blind draw and Mana stays for a play.
            var refresh = new RefreshMarketCommand(view.Viewer);
            if (view.MarketRefreshesThisTurn == 0 && view.Mana >= Catalog.MarketRefreshCost + 1 && HasCommand(legal, refresh))
            {
                int blind = BlindValue(view), market = int.MinValue;
                foreach (var card in view.Market) market = Math.Max(market, CardValue(view, card));
                if (market < blind) return refresh;
            }
            foreach (var c in legal)
            {
                if (!(c is DrawCommand)) continue;
                int slot = ((DrawCommand)c).Slot;
                int value = slot == DrawCommand.Blind ? BlindValue(view) : CardValue(view, view.Market[slot]);
                if (value > bestValue)
                {
                    best = c;
                    bestValue = value;
                }
            }
            return best ?? legal[0];
        }

        static bool HasCommand(IReadOnlyList<ICommand> legal, ICommand c)
        {
            foreach (var x in legal)
                if (x.Equals(c)) return true;
            return false;
        }

        static int CardValue(PlayerView view, CardInstance card)
        {
            if (card == null) return int.MinValue / 2;
            return card.IsCharacter ? CharacterValue(view) : SupportValue(view, card.Support);
        }

        static int CharacterValue(PlayerView view)
        {
            int units = view.OwnUnits.Count;
            foreach (var c in view.Hand)
                if (c.IsCharacter) units++;
            return AiWeights.CharacterCard + (units < AiWeights.ShortUnits ? AiWeights.CharacterCardShort : 0);
        }

        static int SupportValue(PlayerView view, SupportCardDef d) =>
            AiWeights.SupportCard(d.Id) + (d.Category == CardCategory.Trap && HasActiveQuest(view, "Q-17") ? AiWeights.TrapCardTrapper : 0);

        /// <summary>D-06: uniform over the pooled cards; each pool's mix is assumed to be its Catalog mix (order and exact
        /// contents are hidden, V-09).</summary>
        static int BlindValue(PlayerView view)
        {
            long sum = 0, count = 0;
            for (int pool = 0; pool < view.PoolCounts.Count; pool++)
            {
                int n = view.PoolCounts[pool];
                if (n == 0) continue;
                long v = 0, copies = 0;
                if ((CardPool)pool == CardPool.Character)
                {
                    v = CharacterValue(view);
                    copies = 1;
                }
                else
                    foreach (var d in Catalog.SupportCards)
                        if ((d.Pool == SupportPool.Buff) == ((CardPool)pool == CardPool.Buff))
                        {
                            v += (long)SupportValue(view, d) * d.Copies;
                            copies += d.Copies;
                        }
                sum += n * v / copies;
                count += n;
            }
            return count == 0 ? int.MinValue / 2 : (int)(sum / count);
        }

        static bool HasActiveQuest(PlayerView view, string id)
        {
            for (int i = 0; i < view.QuestChoices.Count; i++)
                if (view.QuestChoices[i] == id && view.QuestStatuses[i] == QuestStatus.Active) return true;
            return false;
        }

        // ---------- Evaluation (AI-02) ----------

        /// <summary>What the evaluation needs from the view, computed once per decision.</summary>
        sealed class Context
        {
            public readonly PlayerId Me, Opp;
            public readonly bool[] Hidden = new bool[Board.Cells.Count];
            public readonly HashSet<int> Ghosts = new HashSet<int>();
            public readonly HashSet<string> Quests = new HashSet<string>();
            public readonly int Completed;
            public readonly bool PortalOpen, EnemyPortalOpen;
            public readonly List<Hex> Runes = new List<Hex>(), Wellsprings = new List<Hex>(), EnemyHome = new List<Hex>();

            public Context(PlayerView view, GameMap map)
            {
                Me = view.Viewer;
                Opp = Me.Opponent();
                foreach (var c in view.Cells)
                {
                    Hidden[Board.IndexOf(c.Cell)] = c.Visibility == CellVisibility.Hidden;
                    if (c.Unit != null && c.Unit.IsGhost) Ghosts.Add(c.Unit.Id);
                }
                for (int i = 0; i < view.QuestChoices.Count; i++)
                {
                    if (view.QuestStatuses[i] == QuestStatus.Active) Quests.Add(view.QuestChoices[i]);
                    else if (view.QuestStatuses[i] == QuestStatus.Completed) Completed++;
                }
                PortalOpen = Completed >= Catalog.PortalQuestsRequired;
                EnemyPortalOpen = view.OpponentCompletedQuests.Count >= Catalog.PortalQuestsRequired;
                foreach (var h in Board.Cells)
                {
                    var m = map.Get(h).Marker;
                    if (m == Marker.RuneStone) Runes.Add(h);
                    else if (m == Marker.Wellspring) Wellsprings.Add(h);
                    if (Board.IsHomeZone(h, Opp)) EnemyHome.Add(h);
                }
            }
        }

        static int Eval(GameState s, Context ctx)
        {
            var me = ctx.Me;
            if (s.IsOver) return s.Winner == me ? AiWeights.Win : s.Winner.HasValue ? -AiWeights.Win : 0;
            var progress = s.GetProgress(me);
            int score = 0;
            var own = new List<Unit>();
            var enemies = new List<Unit>();
            foreach (var u in s.Units)
            {
                if (u.Owner == me) own.Add(u);
                else enemies.Add(u);
                score += (u.Owner == me ? 1 : -1) * UnitValue(s, u);
            }

            // Kills (the belief starts at 0, so these are the kills of this command) and towers.
            score += progress.Kills * (AiWeights.Kill + (ctx.Quests.Contains("Q-12") ? AiWeights.QuestKill : 0));
            var ownTower = s.GetTower(me);
            var enemyTower = s.GetTower(ctx.Opp);
            score += AiWeights.OwnTowerHealth * ownTower.Health - AiWeights.EnemyTowerHealth * enemyTower.Health;
            if (ctx.Quests.Contains("Q-13")) score += AiWeights.QuestTowerDamage * progress.TowerDamage;

            score += QuestScore(s, ctx, own, progress);

            // W-01 (v4.0): only the Portal Bearer (U-44) wins on the Portal. Open: pull the Bearer in; closed: the old lead.
            int lead = int.MaxValue, bearerDist = int.MaxValue;
            foreach (var u in own)
            {
                int d = Hex.Distance(u.Pos, Board.Portal);
                score -= AiWeights.PortalDistanceAll * d;
                if (u.Class == UnitClass.PortalBearer) bearerDist = d;
                else lead = Math.Min(lead, d);
            }
            if (ctx.PortalOpen)
            {
                if (bearerDist != int.MaxValue) score -= bearerDist * AiWeights.BearerLeadOpen;
            }
            else if (lead != int.MaxValue)
                score -= lead * (ctx.Completed > 0 ? AiWeights.PortalLeadOneQuest : AiWeights.PortalLead);
            if (ctx.PortalOpen) score += EscortScore(s, ctx, own, enemies, bearerDist != int.MaxValue);
            var onPortal = s.UnitAt(Board.Portal);
            if (onPortal != null && onPortal.Owner == me && ctx.PortalOpen)
                score += onPortal.Class == UnitClass.PortalBearer ? AiWeights.PortalHoldOpen : -AiWeights.OwnBlockerOnOpenPortal;
            if (ctx.PortalOpen && onPortal != null && onPortal.Class != UnitClass.PortalBearer)
            {
                // Portal contest: an enemy blocker on the own open Portal is a target; the own blocker makes way for the own Bearer
                // once the Bearer can reach the Portal this turn (Bearer Move, v4.4; this cancels the block bonus below).
                if (onPortal.Owner != me)
                    score -= AiWeights.EnemyBlockerOnOwnPortal + AiWeights.EnemyBlockerHealth * onPortal.Health;
                else if (ctx.EnemyPortalOpen && bearerDist <= Catalog.PortalBearer.Move)
                    score -= AiWeights.BlockOpenEnemyPortal;
            }
            foreach (var t in s.Torches) // V-12: a few forward torches, spread out
            {
                if (t.Owner != me || !ownTower.IsPlaced || Hex.Distance(t.Pos, ownTower.Pos) < AiWeights.TorchMinTowerDistance) continue;
                bool crowded = false;
                foreach (var o in s.Torches)
                    crowded |= o.Owner == me && o.Id != t.Id && Hex.Distance(o.Pos, t.Pos) <= Catalog.TorchSight;
                if (!crowded) score += AiWeights.TorchForward;
            }
            if (ctx.EnemyPortalOpen)
            {
                // Stop the opponent's Portal win: block the Portal, hit or remove a unit waiting on it, keep others away.
                if (onPortal != null && onPortal.Owner == me) score += AiWeights.BlockOpenEnemyPortal;
                if (onPortal != null && onPortal.Owner != me && onPortal.Class == UnitClass.PortalBearer) // v4.0: only a Bearer threatens
                    score -= AiWeights.EnemyOnOpenPortal + AiWeights.EnemyWaiterHealth * onPortal.Health;
                foreach (var e in enemies)
                {
                    int d = Hex.Distance(e.Pos, Board.Portal);
                    if (d >= 1 && d < 3) score -= AiWeights.EnemyNearOpenPortal * (3 - d);
                    if (e.Class == UnitClass.PortalBearer) // W-01: the enemy Bearer is the one that can win
                        score -= AiWeights.EnemyBearerHealth * e.Health
                            + AiWeights.EnemyBearerStep * Math.Max(0, AiWeights.EnemyBearerRange - d);
                }
            }

            score += SiegeScore(s, ctx, own, enemies, ownTower, enemyTower);

            // Threat to the own tower.
            if (ownTower.IsPlaced)
                foreach (var e in enemies)
                {
                    int d = Hex.Distance(e.Pos, ownTower.Pos);
                    if (d <= AiWeights.TowerThreatRange) score -= AiWeights.TowerThreat * (AiWeights.TowerThreatRange + 1 - d);
                }

            // Position, exploration, efficiency.
            var visible = Visibility.VisibleCells(s, me);
            foreach (var h in visible)
                if (ctx.Hidden[Board.IndexOf(h)]) score += AiWeights.Explore;
            foreach (var u in own)
            {
                var tile = s.Map.Get(u.Pos);
                if (tile.Biome == u.Biome) score += AiWeights.Biome;
                if (u.Class == UnitClass.Gatherer) // U-40: only a Gatherer collects
                {
                    if (tile.Marker == Marker.Wellspring || tile.Marker == Marker.RuneStone) score += AiWeights.GathererOnResource;
                    else score -= AiWeights.GathererApproach * GathererApproach(s, ctx, u);
                }
                else if (u.Class == UnitClass.Besieger && enemyTower.IsPlaced) // U-41: head for the known enemy tower
                    score -= AiWeights.BesiegerTowerApproach * Hex.Distance(u.Pos, enemyTower.Pos);
            }
            score -= AiWeights.ManaSpent * s.GetMana(me) + AiWeights.EnergySpent * s.GetEnergy(me);
            score += AiWeights.CardInHand * s.GetHand(me).Count;

            // Overwatch value and exposure (known enemies only; ghosts at a reduced share: they may have moved).
            foreach (var u in own)
            {
                int risk = 0, watch = 0;
                foreach (var e in enemies)
                {
                    int d = Hex.Distance(e.Pos, u.Pos);
                    if (u.OnOverwatch && d <= e.Def.Move + u.Def.MaxRange) watch++;
                    if (d <= e.Def.Move + e.Def.MaxRange && !(u.Class == UnitClass.Flyer && e.Def.IsMelee)) // U-43
                    {
                        int r = ThreatDamage(e, Combat.AttackDamage(s, e, false)) * AiWeights.RiskPerDamage;
                        risk += ctx.Ghosts.Contains(e.Id) ? r * AiWeights.GhostRiskPercent / 100 : r;
                    }
                }
                if (ctx.PortalOpen && u.Class == UnitClass.PortalBearer) risk = risk * AiWeights.BearerRiskPercent / 100;
                score -= risk;
                if (u.OnOverwatch) score += AiWeights.Overwatch + AiWeights.OverwatchPerThreat * watch;
                if (enemyTower.IsPlaced)
                {
                    int d = Hex.Distance(u.Pos, enemyTower.Pos);
                    if (d >= Catalog.Tower.MinRange && d <= Catalog.Tower.MaxRange) score -= AiWeights.EnemyTowerRange;
                }
                // Caution (interim reading of "next to Hidden cells"): never-seen cells just beyond the unit's sight.
                // Walks only the ring at distance Sight + 1 (hot path: runs for every candidate). The Flyer is the scout (U-43).
                if (u.Class == UnitClass.Flyer) continue;
                int k = u.Def.Sight + 1;
                var h = u.Pos + new Hex(-k, k); // Directions[4] * k
                for (int side = 0; side < 6; side++)
                    for (int step = 0; step < k; step++)
                    {
                        int i = Board.IndexOf(h);
                        if (i >= 0 && ctx.Hidden[i] && !visible.Contains(h)) score -= AiWeights.HiddenNeighbour;
                        h = h.Neighbor(side);
                    }
            }
            return score;
        }

        /// <summary>Siege (round 2, default): push the known enemy tower from the start. Each unit (not the Bearer
        /// or a Gatherer) is pulled toward attack range of it and rewarded inside that range; a Besieger (U-41) much more;
        /// tower damage weighs more. Defence only while a known enemy is adjacent to the own tower or has it in attack range:
        /// then one unit per such enemy holds back.</summary>
        static int SiegeScore(GameState s, Context ctx, List<Unit> own, List<Unit> enemies, Tower ownTower, Tower enemyTower)
        {
            int score = 0, threats = 0;
            if (ownTower.IsPlaced)
                foreach (var e in enemies)
                {
                    int d = Hex.Distance(e.Pos, ownTower.Pos);
                    if (d == 1 || (d >= e.Def.MinRange && d <= e.Def.MaxRange)) threats++;
                }
            // A threat left alive must cost more than the approach penalty its defender escapes (AI02 defend test).
            score -= AiWeights.SiegeThreat * threats;
            if (!enemyTower.IsPlaced && !ownTower.IsPlaced) return score;
            // Unknown enemy tower: aim at the mirror of the own tower (B-04 symmetric board, a guess anyone can make).
            var target = enemyTower.IsPlaced ? enemyTower.Pos : ownTower.Pos.Mirror();
            if (enemyTower.IsPlaced) score -= AiWeights.SiegeTowerDamage * enemyTower.Health;
            int defenders = 0;
            foreach (var u in own)
            {
                if (u.Class == UnitClass.PortalBearer || u.Class == UnitClass.Gatherer) continue;
                if (threats > 0 && defenders < threats && ownTower.IsPlaced)
                {
                    defenders++; // the first units in list order hold back, one per threat
                    score -= AiWeights.SiegeDefendStep * Math.Max(0, Hex.Distance(u.Pos, ownTower.Pos) - 1);
                    continue;
                }
                int f = u.Class == UnitClass.Besieger ? AiWeights.SiegeBesiegerFactor : 1;
                int d = Hex.Distance(u.Pos, target);
                if (enemyTower.IsPlaced && d >= u.Def.MinRange && d <= u.Def.MaxRange) score += f * AiWeights.SiegeInRange;
                else score -= f * AiWeights.SiegeApproachStep * Math.Max(0, d - u.Def.MaxRange);
            }
            return score;
        }

        /// <summary>U-40: steps from the Gatherer to the closest Rune or Wellspring no own Gatherer stands on (0 if none).</summary>
        static int GathererApproach(GameState s, Context ctx, Unit g)
        {
            int best = int.MaxValue;
            foreach (var list in new[] { ctx.Runes, ctx.Wellsprings })
                foreach (var h in list)
                {
                    var on = s.UnitAt(h);
                    if (on != null && on.Owner == ctx.Me && on.Class == UnitClass.Gatherer) continue;
                    best = Math.Min(best, Hex.Distance(g.Pos, h));
                }
            return best == int.MaxValue ? 0 : best;
        }

        /// <summary>W-01 Bearer escort (PM phase 3, v4.1 nimble Bearer; v4.2 it starts in front of the own tower, the whole way is scored), while the own Portal is open: known enemies on its way
        /// are hit or pushed away (they threaten it; own units are passed over) and the Portal is guarded.</summary>
        static int EscortScore(GameState s, Context ctx, List<Unit> own, List<Unit> enemies, bool hasBearer)
        {
            int score = 0, guards = 0;
            foreach (var u in own)
                if (u.Class != UnitClass.PortalBearer && Hex.Distance(u.Pos, Board.Portal) == 1 && guards < AiWeights.PortalGuards)
                {
                    guards++;
                    score += AiWeights.PortalGuard;
                }
            foreach (var e in enemies)
            {
                int d = Hex.Distance(e.Pos, Board.Portal);
                if (d < 3) score -= AiWeights.EnemyNearOwnOpenPortal * (3 - d);
            }
            if (!hasBearer) return score;
            Unit bearer = null;
            foreach (var u in own)
                if (u.Class == UnitClass.PortalBearer) bearer = u;
            // The way: greedy steps toward the Portal (first direction in Hex.Directions order that gets closer).
            var c = bearer.Pos;
            while (c != Board.Portal)
            {
                for (int dir = 0; dir < 6; dir++)
                {
                    var n = c.Neighbor(dir);
                    if (Hex.Distance(n, Board.Portal) < Hex.Distance(c, Board.Portal)) { c = n; break; }
                }
                var on = s.UnitAt(c);
                if (on == null || on.Id == bearer.Id || c == Board.Portal) continue; // the Portal itself is scored above
                if (on.Owner != ctx.Me) score -= AiWeights.BearerPathEnemy; // U-44 v4.1: nimble, own units no longer block its way
            }
            return score;
        }

        /// <summary>Risk estimate of one enemy hit: it may come as a move-attack, so a Rider's Charge (U-02) is assumed.</summary>
        internal static int ThreatDamage(Unit enemy, int plainDamage) =>
            plainDamage + (enemy.Class == UnitClass.Rider ? Catalog.RiderChargeBonus : 0);

        static int UnitValue(GameState s, Unit u)
        {
            int atk = u.Def.Attack;
            if (u.Buff != null && u.Buff.Kind == EffectKind.AttackBonus) atk += u.Buff.Def.Amount;
            if (u.Debuff != null && u.Debuff.Kind == EffectKind.AttackPenalty) atk -= u.Debuff.Def.Amount;
            int v = AiWeights.UnitBase + AiWeights.HealthPoint * u.Health + AiWeights.AttackPoint * Math.Max(0, atk);
            if (u.Buff != null && u.Buff.Kind == EffectKind.BlockNextDamage) v += AiWeights.Shield;
            if (u.IsRooted) v -= AiWeights.Rooted;
            if (u.Debuff != null && u.Debuff.Kind == EffectKind.Poison) v -= AiWeights.PoisonPerTurn * u.Debuff.TurnsLeft;
            return v;
        }

        /// <summary>Progress on the own Active quests (§8).</summary>
        static int QuestScore(GameState s, Context ctx, List<Unit> own, PlayerProgress progress)
        {
            int score = 0;
            var q = ctx.Quests;
            if (q.Contains("Q-10") || q.Contains("Q-11"))
            {
                int held = 0;
                foreach (var h in ctx.Runes)
                {
                    var u = s.UnitAt(h);
                    if (u != null && u.Owner == ctx.Me) held++;
                }
                if (q.Contains("Q-10") && held > 0) score += AiWeights.QuestRuneHeld;
                if (q.Contains("Q-11")) score += held * AiWeights.QuestRunePerStone + (held >= 2 ? AiWeights.QuestRuneBoth : 0);
                if (held < (q.Contains("Q-11") ? 2 : 1)) score -= AiWeights.QuestApproach * Approach(s, ctx, own, ctx.Runes);
            }
            if (q.Contains("Q-15"))
            {
                int amount = Quest("Q-15").Amount, n = 0;
                foreach (var u in own)
                    if (s.Map.Get(u.Pos).Biome == u.Biome) n++;
                score += Math.Min(n, amount) * AiWeights.QuestBiomeUnit + (n >= amount ? AiWeights.QuestBiomeAll : 0);
            }
            if (q.Contains("Q-17"))
            {
                score += AiWeights.QuestTrapSprung * progress.TrapsSprung;
                foreach (var t in s.Traps)
                    if (t.Owner == ctx.Me) score += AiWeights.QuestTrap;
            }
            if (q.Contains("Q-18"))
            {
                bool on = false;
                foreach (var h in ctx.Wellsprings)
                {
                    var u = s.UnitAt(h);
                    on |= u != null && u.Owner == ctx.Me;
                }
                score += on ? AiWeights.QuestWellspring : -AiWeights.QuestApproach * Approach(s, ctx, own, ctx.Wellsprings);
            }
            if (q.Contains("Q-19"))
            {
                int amount = Quest("Q-19").Amount, n = 0;
                foreach (var u in own)
                    if (Board.IsHomeZone(u.Pos, ctx.Opp)) n++;
                score += Math.Min(n, amount) * AiWeights.QuestDeepRaidUnit;
                if (n < amount) score -= AiWeights.QuestApproach * Approach(s, ctx, own, ctx.EnemyHome);
            }
            return score;
        }

        /// <summary>Steps from the closest own unit to the closest target cell not held by an own unit (0 if none).</summary>
        static int Approach(GameState s, Context ctx, List<Unit> own, List<Hex> targets)
        {
            int best = int.MaxValue;
            foreach (var t in targets)
            {
                var on = s.UnitAt(t);
                if (on != null && on.Owner == ctx.Me) continue;
                foreach (var u in own) best = Math.Min(best, Hex.Distance(u.Pos, t));
            }
            return best == int.MaxValue ? 0 : best;
        }

        static QuestDef Quest(string id)
        {
            foreach (var d in Catalog.Quests)
                if (d.Id == id) return d;
            throw new KeyNotFoundException(id);
        }
    }
}
