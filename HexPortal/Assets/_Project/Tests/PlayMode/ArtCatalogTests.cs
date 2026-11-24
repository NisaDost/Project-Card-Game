using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using HexPortal.Core;
using HexPortal.Core.Data;
using NUnit.Framework;
using UnityEngine;

namespace HexPortal.Game.Tests
{
    /// <summary>The theme config (ArtCatalog) covers every Core key that can be shown: classes, the tower, cards,
    /// quests, passives, map events, card categories, biomes and markers.</summary>
    public class ArtCatalogTests
    {
        /// <summary>GUI 3.1: every icon in the theme is a drawn icon key (Icons.cs), never a glyph; and no client source
        /// uses emoji or Unicode pictographs (arrows, dingbats, misc symbols, chess/card suits).</summary>
        [Test]
        public void Theme_IconsAreDrawnAndNoPictographs()
        {
            foreach (var a in ArtCatalog.Units.Values) Assert.That(Icons.Has(a.Icon), Is.True, a.Name + " icon " + a.Icon);
            Assert.That(Icons.Has(ArtCatalog.Tower.Icon), Is.True, "tower icon");
            foreach (var kv in ArtCatalog.Items)
                if (kv.Value.EffectIcon != null) Assert.That(Icons.Has(kv.Value.EffectIcon), Is.True, kv.Key + " effect icon");
            foreach (var kv in ArtCatalog.CategoryIcons) Assert.That(Icons.Has(kv.Value), Is.True, kv.Key + " category icon");
            foreach (var kv in ArtCatalog.Markers)
                if (!string.IsNullOrEmpty(kv.Value.Icon)) Assert.That(Icons.Has(kv.Value.Icon), Is.True, kv.Key + " marker icon");
            var dir = Path.Combine(Application.dataPath, "_Project", "Game");
            var bad = new Regex(@"[←-⇿⌀-⏿①-⓿■-➿⤀-⯿†∞]|[\uD800-\uDBFF]");
            foreach (var file in Directory.GetFiles(dir, "*.cs", SearchOption.AllDirectories)
                         .Concat(Directory.GetFiles(dir, "*.uxml", SearchOption.AllDirectories)))
            {
                var lines = File.ReadAllLines(file);
                for (int i = 0; i < lines.Length; i++)
                {
                    var code = lines[i].TrimStart();
                    if (code.StartsWith("//") || code.StartsWith("<!--")) continue;
                    Assert.That(bad.IsMatch(lines[i]), Is.False, Path.GetFileName(file) + ":" + (i + 1) + " " + lines[i].Trim());
                }
            }
        }

        [Test]
        public void Theme_EveryKeyHasAnEntry()
        {
            foreach (UnitClass c in Enum.GetValues(typeof(UnitClass)))
            {
                Assert.That(ArtCatalog.Units.ContainsKey(c), Is.True, c.ToString());
                var a = ArtCatalog.Unit(c);
                Assert.That(a.Name, Is.Not.Empty, c + " name");
                Assert.That(a.OwnRef, Is.Not.Empty, c + " own ref");
                Assert.That(a.Icon, Is.Not.Empty, c + " icon");
                Assert.That(a.Ability, Is.Not.Empty, c + " ability");
                Assert.That(ArtCatalog.UnitMesh(c).vertexCount, Is.GreaterThan(0), c + " model");
            }
            Assert.That(ArtCatalog.Tower.Name, Is.Not.Empty);
            Assert.That(ArtCatalog.TowerMesh.vertexCount, Is.GreaterThan(0));

            var ids = Catalog.SupportCards.Select(d => d.Id).Concat(Catalog.Quests.Select(q => q.Id))
                .Concat(Catalog.Passives.Select(p => p.Id)).Concat(Catalog.MapEvents.Select(e => e.Id));
            foreach (var id in ids)
            {
                Assert.That(ArtCatalog.Items.ContainsKey(id), Is.True, id);
                Assert.That(ArtCatalog.Name(id), Is.Not.EqualTo(id).And.Not.Empty, id + " name");
            }
            foreach (var d in Catalog.SupportCards) Assert.That(ArtCatalog.Text(d.Id), Is.Not.Empty, d.Id + " text");
            foreach (CardCategory c in Enum.GetValues(typeof(CardCategory)))
                Assert.That(ArtCatalog.CategoryIcons.ContainsKey(c), Is.True, c.ToString());
            foreach (Biome b in Enum.GetValues(typeof(Biome)))
                if (b != Biome.None) Assert.That(ArtCatalog.Biomes.ContainsKey(b), Is.True, b.ToString());
            foreach (Marker m in Enum.GetValues(typeof(Marker)))
            {
                Assert.That(ArtCatalog.Markers.ContainsKey(m), Is.True, m.ToString());
                if (m != Marker.None && m != Marker.Void) // B-25: Void is never drawn
                    Assert.That(ArtCatalog.MarkerOf(m).Mesh().vertexCount, Is.GreaterThan(0), m + " prop");
            }
        }


        // ---------- Numbers in texts come from Catalog (rule: no numbers in the client) ----------
        // Two checks: (1) every number shown in a rendered text equals a Catalog value that belongs to that entry, so a
        // stale or wrong number fails even if it came from the wrong Catalog field; (2) ArtCatalog.cs source has no
        // digit inside a string literal, so a new entry cannot hard-code a number and slip past (1) by accident.

        static readonly Regex Number = new Regex(@"\d+");

        static void AssertNumbersFrom(string what, string text, params int[] allowed)
        {
            foreach (System.Text.RegularExpressions.Match m in Number.Matches(text ?? ""))
                Assert.That(allowed, Does.Contain(int.Parse(m.Value)), what + ": \"" + m.Value + "\" is not a Catalog value in \"" + text + "\"");
        }

        static int[] DefNumbers(UnitDef d, params int[] extra) =>
            new[] { d.Cost, d.Attack, d.Health, d.Move, d.Sight, d.MinRange, d.MaxRange }.Concat(extra).ToArray();

        [Test]
        public void Theme_TextNumbersMatchCatalog()
        {
            foreach (var d in Catalog.SupportCards)
                AssertNumbersFrom(d.Id, ArtCatalog.Text(d.Id), d.Amount, d.Cost, Catalog.TimedEffectTurns, Catalog.PushCollisionDamage);
            foreach (var q in Catalog.Quests)
                AssertNumbersFrom(q.Id, ArtCatalog.Text(q.Id), q.Amount, q.Round, Catalog.QuestHoldTurns);
            foreach (var p in Catalog.Passives)
                AssertNumbersFrom(p.Id, ArtCatalog.Text(p.Id), p.Amount, p.Round);
            foreach (var e in Catalog.MapEvents)
                AssertNumbersFrom(e.Id, ArtCatalog.Text(e.Id));

            foreach (UnitClass c in Enum.GetValues(typeof(UnitClass)))
            {
                int[] extra;
                switch (c)
                {
                    case UnitClass.Rider: extra = new[] { Catalog.RiderChargeBonus }; break;
                    case UnitClass.Mage: extra = new[] { Catalog.MageSplashDamage }; break;
                    case UnitClass.Healer: extra = new[] { Catalog.HealerHealAmount }; break;
                    case UnitClass.Gatherer: extra = new[] { Catalog.RuneManaBonus, Catalog.WellspringEnergyBonus }; break;
                    case UnitClass.Besieger: extra = new[] { Catalog.BesiegerTowerAttack }; break;
                    default: extra = new int[0]; break;
                }
                AssertNumbersFrom(c + " ability", ArtCatalog.Ability(c), DefNumbers(HexPortal.Core.Unit.DefOf(c), extra));
            }
            AssertNumbersFrom("Tower ability", ArtCatalog.Tower.Ability, Catalog.TowerShotsPerOpponentTurn);
            AssertNumbersFrom("ChargeNote", ArtCatalog.ChargeNote, Catalog.RiderChargeBonus);

            // Strings.cs texts that state a rule number (UI chrome like "2 kişi" or the tutorial "1/4" counter is not a rule number).
            AssertNumbersFrom("ChooseQuests", Strings.ChooseQuests, Catalog.QuestPick);
            AssertNumbersFrom("ReasonPickThree", Strings.ReasonPickThree, Catalog.QuestPick);
            AssertNumbersFrom("ChoosePassive", Strings.ChoosePassive, Catalog.PassivePick);
            AssertNumbersFrom("PlaceUnits", Strings.PlaceUnits, Catalog.MinPlacedCharacters);
            AssertNumbersFrom("InfoActions", Strings.InfoActions, Catalog.EnergyPerAction, Catalog.MoveAttackEnergy);
            AssertNumbersFrom("TutorialStep1", Strings.TutorialStep1.Substring(3), Catalog.EnergyPerAction, Catalog.MoveAttackEnergy);
            AssertNumbersFrom("TutorialStep4", Strings.TutorialStep4.Substring(3), Catalog.PortalQuestsRequired);
        }

        [Test]
        public void Theme_SourceHasNoDigitInStringLiterals()
        {
            string path = Path.Combine(Application.dataPath, "_Project/Game/Theme/ArtCatalog.cs");
            Assume.That(File.Exists(path), "source not available (player build)");
            var literal = new Regex(@"""(?:[^""\\]|\\.)*""");
            int line = 0;
            foreach (var src in File.ReadAllLines(path))
            {
                line++;
                string code = src;
                int comment = code.IndexOf("//", StringComparison.Ordinal);
                foreach (System.Text.RegularExpressions.Match m in literal.Matches(code))
                {
                    if (comment >= 0 && m.Index > comment) break;
                    if (Regex.IsMatch(m.Value, "^\"[A-Z]-[0-9]+\"$")) continue; // rule-id key (C-10, Q-13 ...), not shown
                    Assert.That(Regex.IsMatch(m.Value, @"\d"), Is.False, "ArtCatalog.cs:" + line + " literal " + m.Value + " has a digit; build it from Catalog");
                }
            }
        }
        /// <summary>B-15 river tile must not read as Player A (blue) or B (red): clearly different hue and visible contrast.</summary>
        [Test]
        public void Theme_RiverDistinctFromOwnerColours()
        {
            var river = ArtCatalog.MarkerOf(Marker.River).TileColor;
            UnityEngine.Color.RGBToHSV(river, out float hr, out _, out _);
            foreach (var owner in new[] { ArtCatalog.OwnerA, ArtCatalog.OwnerB })
            {
                UnityEngine.Color.RGBToHSV(owner, out float ho, out _, out _);
                float d = UnityEngine.Mathf.Abs(hr - ho); d = UnityEngine.Mathf.Min(d, 1f - d);
                Assert.That(d * 360f, Is.GreaterThan(35f), "hue distance to " + owner);
                float rgb = UnityEngine.Mathf.Abs(river.r - owner.r) + UnityEngine.Mathf.Abs(river.g - owner.g) + UnityEngine.Mathf.Abs(river.b - owner.b);
                Assert.That(rgb, Is.GreaterThan(0.5f), "RGB distance to " + owner);
            }
        }
    }
}
