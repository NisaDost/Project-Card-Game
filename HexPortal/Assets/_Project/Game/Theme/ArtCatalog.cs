using System;
using System.Collections.Generic;
using System.Linq;
using HexPortal.Core;
using HexPortal.Core.Data;
using UnityEngine;

namespace HexPortal.Game
{
    /// <summary>
    /// The ONE theme config for everything visible: display names, descriptions, icons, models and palettes, keyed by
    /// the Core code names (UnitClass, card/quest/passive/event ids, Biome, Marker). Rules and Core names never change
    /// with a theme; a later art phase swaps the data here (names, icon glyphs or sprites, model recipes or prefabs,
    /// palettes, sound ids). Views and UI look things up by key and never switch on a class themselves.
    /// Numbers in descriptions come from Catalog, never typed in here.
    /// </summary>
    public static class ArtCatalog
    {
        /// <summary>A unit class (or the tower): what the player sees.</summary>
        public sealed class UnitArt
        {
            public string Name;            // "Okçu"
            public string OwnRef;          // possessive for notices, "Okçun"
            public string Letter;          // one-letter tag
            public string Icon;            // drawn icon key (Icons.cs); a sprite reference can replace it later
            public string Ability;         // UX-11 ability line
            public Action<LowPoly.Builder> Model; // model recipe (a prefab reference can replace it later)
            public float ModelScale = 1.35f;
            public float Hover;            // model lift above the tile (U-43 Flyer reads as flying)
            public int TowerAttack;        // shown next to Attack when the class hits towers harder (U-41); 0 = same
            public string SoundId;         // future, unused
        }

        /// <summary>A card, quest, passive or map event.</summary>
        public sealed class ItemArt
        {
            public string Name;
            public string Text;            // one-line description (UX-07)
            public string EffectIcon;      // buff/debuff chip icon key (Icons.cs; cards only)
        }

        public sealed class BiomeArt { public string Name; public Color Color; }

        /// <summary>Icon: the small drawn icon (Icons.cs key) above a unit standing on the marker (UX-16; empty = none).</summary>
        public sealed class MarkerArt { public Color Color; public Func<Mesh> Mesh; public string Icon = ""; public Color TileColor = Color.clear; public bool Glow; }

        public static readonly Dictionary<UnitClass, UnitArt> Units = new Dictionary<UnitClass, UnitArt>
        {
            [UnitClass.Guardian] = new UnitArt { Name = "Muhafız", OwnRef = "Muhafızın", Letter = "M", Icon = "shield",
                Ability = "Siper: Komşu dost birimler ve kule saldırıyla hedef alınamaz", Model = GrayboxModels.Guardian },
            [UnitClass.Rider] = new UnitArt { Name = "Süvari", OwnRef = "Süvarin", Letter = "S", Icon = "horse",
                Ability = "Atik: Birimlerin üstünden geçer. Hücum: İlerle-saldırda +" + Catalog.RiderChargeBonus + " Saldırı", Model = GrayboxModels.Rider },
            [UnitClass.Archer] = new UnitArt { Name = "Okçu", OwnRef = "Okçun", Letter = "O", Icon = "bow",
                Ability = "Uzak atış: Hat üzerindeki hiçbir şey atışı engellemez", Model = GrayboxModels.Archer },
            [UnitClass.Mage] = new UnitArt { Name = "Büyücü", OwnRef = "Büyücün", Letter = "B", Icon = "orb",
                Ability = "Patlama: Hedefe komşu düşmanlar " + Catalog.MageSplashDamage + " hasar alır", Model = GrayboxModels.Mage },
            [UnitClass.Healer] = new UnitArt { Name = "Şifacı", OwnRef = "Şifacın", Letter = "Ş", Icon = "cross",
                Ability = "Şifa: Tur başında komşu dostlar +" + Catalog.HealerHealAmount + " Can", Model = GrayboxModels.Healer },
            // U-44 (v4.0): not a card; spawned when the Portal opens. Numbers come from Catalog.PortalBearer.
            [UnitClass.PortalBearer] = new UnitArt { Name = "Portal Taşıyıcı", OwnRef = "Portal Taşıyıcın", Letter = "T", Icon = "portal",
                Ability = "Portal açılınca gelir. Kart değildir, biyomu yoktur", Model = GrayboxModels.PortalBearer },
            // §3.4 (v4.0) new classes. Names and models are temporary (M8); numbers come from Catalog.
            [UnitClass.Gatherer] = new UnitArt { Name = "Toplayıcı", OwnRef = "Toplayıcın", Letter = "P", Icon = "pick",
                Ability = "Toplama: Kaynak toplayan tek sınıf. Tur başında Rün Taşı'nda +" + Catalog.RuneManaBonus + " Mana, Kaynak'ta +"
                    + Catalog.WellspringEnergyBonus + " Enerji", Model = GrayboxModels.Gatherer },
            [UnitClass.Besieger] = new UnitArt { Name = "Kuşatmacı", OwnRef = "Kuşatmacın", Letter = "K", Icon = "hammer",
                Ability = "Kuşatma: Kuleye " + Catalog.BesiegerTowerAttack + " hasar verir, birimlere yalnızca " + HexPortal.Core.Unit.DefOf(UnitClass.Besieger).Attack,
                Model = GrayboxModels.Besieger, TowerAttack = Catalog.BesiegerTowerAttack },
            [UnitClass.Assassin] = new UnitArt { Name = "Suikastçı", OwnRef = "Suikastçın", Letter = "U", Icon = "dagger",
                Ability = "Suikast: " + HexPortal.Core.Unit.DefOf(UnitClass.Assassin).MaxRange + " karoya kadar atılıp vurur. Öldürürse yerine döner, öldüremezse hedefin yanında kalır. Yakın dövüşçü: Uçan'a vuramaz",
                Model = GrayboxModels.Assassin },
            [UnitClass.Flyer] = new UnitArt { Name = "Uçan", OwnRef = "Uçanın", Letter = "Ç", Icon = "wing",
                Ability = "Uçuş: Dağ, Nehir, Lav ve birimlerin üstünden geçer, Nehir'de durabilir. Lav ve tuzaktan etkilenmez. Yakın dövüş saldırılarından hasar almaz",
                Model = GrayboxModels.Flyer, Hover = 0.45f },
        };

        public static readonly UnitArt Tower = new UnitArt { Name = "Kule", Icon = "tower", Model = GrayboxModels.Tower, ModelScale = 1f,
            Ability = "Hareket etmez. Rakibin turunda menzilinde duran, sahaya çıkan ya da saldıran tek birime " + Catalog.TowerShotsPerOpponentTurn + " kez ateş eder" };

        /// <summary>UX-11 note on a unit whose move-attack has a charge bonus (U-02 Hücum).</summary>
        public static readonly string ChargeNote = " (+" + Catalog.RiderChargeBonus + " Hücum ile ilerle-saldırda)";

        // Catalog lookups for the texts below: every number in a text comes from here (ArtCatalogTests checks it).
        static SupportCardDef Card(string id) => Catalog.SupportCards.First(d => d.Id == id);
        static QuestDef Quest(string id) => Catalog.Quests.First(d => d.Id == id);
        static PassiveDef Passive(string id) => Catalog.Passives.First(d => d.Id == id);
        static readonly string Turns = Catalog.TimedEffectTurns + " tur";

        public static readonly Dictionary<string, ItemArt> Items = new Dictionary<string, ItemArt>
        {
            ["C-10"] = new ItemArt { Name = "Öfke", Text = "+" + Card("C-10").Amount + " Saldırı, " + Turns, EffectIcon = "sword" },
            ["C-11"] = new ItemArt { Name = "Dev Gücü", Text = "+" + Card("C-11").Amount + " Saldırı, kalıcı", EffectIcon = "sword" },
            ["C-12"] = new ItemArt { Name = "Kalkan", Text = "Sonraki hasarı engeller", EffectIcon = "shield" },
            ["C-13"] = new ItemArt { Name = "Şifa İksiri", Text = "+" + Card("C-13").Amount + " Can", EffectIcon = "heart" },
            ["C-14"] = new ItemArt { Name = "Rüzgâr Adımı", Text = "Bu tur +" + Card("C-14").Amount + " Hareket", EffectIcon = "boot" },
            ["C-15"] = new ItemArt { Name = "Işınlanma", Text = "Dost birimi boş karoya taşır", EffectIcon = "portal" },
            ["C-16"] = new ItemArt { Name = "Zayıflık", Text = "−" + Card("C-16").Amount + " Saldırı, " + Turns, EffectIcon = "weak" },
            ["C-17"] = new ItemArt { Name = "Zehir", Text = "Tur başında −" + Card("C-17").Amount + " Can, " + Turns, EffectIcon = "poison" },
            ["C-18"] = new ItemArt { Name = "İtme", Text = "Düz yönde " + Card("C-18").Amount + " karo iter, çarparsa " + Catalog.PushCollisionDamage + " hasar", EffectIcon = "push" },
            ["C-19"] = new ItemArt { Name = "Kök Salma", Text = "Hareket edemez, " + Turns, EffectIcon = "anchor" },
            ["C-20"] = new ItemArt { Name = "Diken Tuzağı", Text = "Tuzak: " + Card("C-20").Amount + " hasar", EffectIcon = "spike" },
            ["C-21"] = new ItemArt { Name = "Ayna Tuzağı", Text = "Tuzak: başlangıca ışınlar", EffectIcon = "mirror" },
            ["Q-10"] = new ItemArt { Name = "Rün Bekçisi", Text = "Aynı rün taşını tut" },
            ["Q-11"] = new ItemArt { Name = "Çift Rün", Text = "İki farklı rün taşında birimin olsun" },
            ["Q-12"] = new ItemArt { Name = "Avcı", Text = Quest("Q-12").Amount + " düşman birimi yok et" },
            ["Q-13"] = new ItemArt { Name = "Kuşatma", Text = "Rakip kuleye toplam " + Quest("Q-13").Amount + " hasar ver" },
            ["Q-14"] = new ItemArt { Name = "Sağlam Kale", Text = Quest("Q-14").Round + ". raunt sonunda kule Canı " + Quest("Q-14").Amount + " veya üstü" },
            ["Q-15"] = new ItemArt { Name = "Biyom Ustası", Text = Quest("Q-15").Amount + " birimin aynı anda kendi biyomunda" },
            ["Q-16"] = new ItemArt { Name = "Kayıpsız", Text = Quest("Q-16").Round + ". raunt sonuna kadar birim kaybetme" },
            ["Q-17"] = new ItemArt { Name = "Tuzakçı", Text = "Tuzağın bir düşmanda tetiklensin" },
            ["Q-18"] = new ItemArt { Name = "Kaynak Lordu", Text = "Kaynak karosunu tut" },
            ["Q-19"] = new ItemArt { Name = "Derin Akın", Text = "Rakip başlangıç bölgesinde " + Quest("Q-19").Amount + " birimin olsun" },
            ["P-01"] = new ItemArt { Name = "Son Nefes", Text = "İlk ölen birimin " + Passive("P-01").Amount + " Can ile geri gelir" },
            ["P-02"] = new ItemArt { Name = "Tuzak Ustası", Text = "Tuzaklar +" + Passive("P-02").Amount + " hasar verir" },
            ["P-03"] = new ItemArt { Name = "Hızlı Başlangıç", Text = Passive("P-03").Round + ". rauntta +" + Passive("P-03").Amount + " Mana" },
            ["P-04"] = new ItemArt { Name = "Kalın Duvar", Text = "Kulene gelen ilk " + Passive("P-04").Amount + " hasar engellenir" },
            ["P-05"] = new ItemArt { Name = "Pazarcı", Text = "İlk Pazar alımında +" + Passive("P-05").Amount + " kör kart" },
            ["P-06"] = new ItemArt { Name = "Portal Bekçisi", Text = "Portal'a giren rakip " + Passive("P-06").Amount + " hasar alır" },
            ["E-10"] = new ItemArt { Name = "Deprem", Text = "" },
            ["E-11"] = new ItemArt { Name = "Biyom Kayması", Text = "" },
            ["E-12"] = new ItemArt { Name = "Rün Yağmuru", Text = "" },
        };

        /// <summary>Card category icon keys (UX-07 card icon, Icons.cs).</summary>
        public static readonly Dictionary<CardCategory, string> CategoryIcons = new Dictionary<CardCategory, string>
        {
            [CardCategory.Power] = "sword", [CardCategory.Protection] = "shield", [CardCategory.Movement] = "boot",
            [CardCategory.Curse] = "poison", [CardCategory.Control] = "anchor", [CardCategory.Trap] = "spike",
        };

        /// <summary>A-02 biome palette (Forest green, Desert orange, Snow light blue).</summary>
        public static readonly Dictionary<Biome, BiomeArt> Biomes = new Dictionary<Biome, BiomeArt>
        {
            [Biome.Forest] = new BiomeArt { Name = "Orman", Color = new Color(0.30f, 0.70f, 0.30f) },
            [Biome.Desert] = new BiomeArt { Name = "Çöl", Color = new Color(0.95f, 0.60f, 0.20f) },
            [Biome.Snow] = new BiomeArt { Name = "Kar", Color = new Color(0.70f, 0.88f, 1.00f) },
        };
        public static readonly Color NoBiomeColor = new Color(0.75f, 0.45f, 0.90f);

        /// <summary>A-03 marker props. Marker.None has no prop.</summary>
        public static readonly Dictionary<Marker, MarkerArt> Markers = new Dictionary<Marker, MarkerArt>
        {
            [Marker.None] = new MarkerArt { Color = Color.clear, Mesh = null },
            [Marker.RuneStone] = new MarkerArt { Color = new Color(0.55f, 0.25f, 0.85f), Mesh = () => LowPoly.Rune, Icon = "mana" },
            [Marker.Wellspring] = new MarkerArt { Color = new Color(0.1f, 0.85f, 0.95f), Mesh = () => LowPoly.Wellspring, Icon = "energy" },
            [Marker.Portal] = new MarkerArt { Color = new Color(0.95f, 0.3f, 0.9f), Mesh = () => LowPoly.Portal },
            [Marker.Mountain] = new MarkerArt { Color = new Color(0.35f, 0.33f, 0.32f), Mesh = () => LowPoly.Rock, TileColor = new Color(0.52f, 0.50f, 0.49f) },
            // B-15 / B-16 (v4.0): no biome; the tile itself is the terrain. River = teal-green water (hue ~170°, far from
            // OwnerA blue ~222° and the Snow biome), Lava = glowing orange.
            [Marker.River] = new MarkerArt { Color = new Color(0.70f, 1.00f, 0.88f), Mesh = () => LowPoly.River, TileColor = new Color(0.05f, 0.60f, 0.50f) },
            [Marker.Lava] = new MarkerArt { Color = new Color(1.00f, 0.85f, 0.20f), Mesh = () => LowPoly.Lava, TileColor = new Color(1.00f, 0.38f, 0.05f), Glow = true },
            [Marker.Void] = new MarkerArt { Color = Color.clear, Mesh = null }, // B-25: never drawn
        };
        public static readonly Color FogColor = new Color(0.16f, 0.17f, 0.24f); // UX-09 Hidden cloud
        public static readonly Color OwnTrapColor = new Color(0.8f, 0.3f, 1f);
        public static readonly Color HeldGlow = new Color(1f, 0.85f, 0.3f);
        /// <summary>V-12 torch flame and its Sight radius hint.</summary>
        public static readonly Color TorchColor = new Color(1f, 0.62f, 0.15f);
        public static readonly Color TorchRadiusColor = new Color(1f, 0.75f, 0.3f, 0.35f);
        public static readonly Color OwnerA = new Color(0.20f, 0.45f, 1.00f);
        public static readonly Color OwnerB = new Color(0.95f, 0.20f, 0.25f);

        /// <summary>Future: event type name → sound id (A-04, Faz 2). Empty until audio exists.</summary>
        public static readonly Dictionary<string, string> EventSounds = new Dictionary<string, string>();

        // ---------- Lookups (the only way views and UI reach theme data) ----------

        public static UnitArt Unit(UnitClass c) => Units[c];
        public static string UnitName(UnitClass c) => Units[c].Name;
        public static string UnitIcon(UnitClass c) => Units[c].Icon;
        public static string UnitLetter(UnitClass c) => Units[c].Letter;
        public static string Ability(UnitClass c) => Units[c].Ability;
        /// <summary>"Okçun" (own) / "Rakip Okçu" (enemy) for notices and the event log.</summary>
        public static string UnitRef(UnitClass c, bool own) => own ? Units[c].OwnRef : Strings.EnemyPrefix + Units[c].Name;
        public static Mesh UnitMesh(UnitClass c) => LowPoly.Model("unit." + c, Units[c].Model);
        public static Mesh TowerMesh => LowPoly.Model("tower", Tower.Model);

        public static string Name(string id) => id != null && Items.TryGetValue(id, out var a) ? a.Name : id ?? "";
        public static string Text(string id) => id != null && Items.TryGetValue(id, out var a) ? a.Text : "";
        public static string EffectIcon(string id) => id != null && Items.TryGetValue(id, out var a) && a.EffectIcon != null ? a.EffectIcon : "star";
        public static string CardIcon(CardCategory c) => CategoryIcons.TryGetValue(c, out var s) ? s : "spike";

        public static string BiomeName(Biome b) => Biomes.TryGetValue(b, out var a) ? a.Name : "";
        public static Color BiomeColor(Biome b) => Biomes.TryGetValue(b, out var a) ? a.Color : NoBiomeColor;
        public static Color OwnerColor(PlayerId p) => p == PlayerId.A ? OwnerA : OwnerB;
        public static MarkerArt MarkerOf(Marker m) => Markers[m];
    }
}
