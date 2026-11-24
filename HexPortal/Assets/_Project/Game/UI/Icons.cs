using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace HexPortal.Game
{
    /// <summary>
    /// Drawn UI icons (no emoji, no Unicode pictographs). Each icon is a stroke path on a 24×24 grid, drawn with the
    /// UI Toolkit vector API (Painter2D) in the element's text colour. Keys are plain names ("mana", "tower", ...) so
    /// ArtCatalog can refer to them and a later art phase can swap them for sprites without touching the views.
    /// Path syntax (absolute, space separated): M x y, L x y, C x1 y1 x2 y2 x y, Z, O cx cy r (circle), E cx cy rx ry (ellipse).
    /// </summary>
    public static class Icons
    {
        struct Def { public string Path; public bool Fill; }

        static readonly Dictionary<string, Def> Defs = new Dictionary<string, Def>
        {
            ["tower"] = new Def { Path = "M 5 21 L 19 21 M 7 21 L 7 9 L 17 9 L 17 21 M 6 9 L 6 4 L 9 4 L 9 6 L 11 6 L 11 4 L 13 4 L 13 6 L 15 6 L 15 4 L 18 4 L 18 9 Z" },
            ["mana"] = new Def { Path = "M 12 2 L 18 10 L 12 22 L 6 10 Z M 6 10 L 18 10", Fill = true },
            ["energy"] = new Def { Path = "M 13 2 L 5 14 L 11 14 L 10 22 L 18 10 L 12 10 Z", Fill = true },
            ["heart"] = new Def { Path = "M 12 20 C 9 18 5 15 5 10 C 5 6 10 5 12 8 C 14 5 19 6 19 10 C 19 15 15 18 12 20 Z" },
            ["sword"] = new Def { Path = "M 14 4 L 20 4 L 20 10 L 9 21 L 6 18 Z M 5 15 L 9 19 M 3 21 L 6 18" },
            ["boot"] = new Def { Path = "M 7 3 L 7 12 L 4 16 L 4 20 L 20 20 L 20 17 L 14 14 L 14 3 Z" },
            ["range"] = new Def { Path = "O 12 12 8 O 12 12 3 M 12 1 L 12 5 M 12 19 L 12 23 M 1 12 L 5 12 M 19 12 L 23 12" },
            ["cards"] = new Def { Path = "M 4 5 L 15 5 L 15 20 L 4 20 Z M 9 3 L 18 3 C 19 3 20 4 20 5 L 20 18" },
            ["deck"] = new Def { Path = "M 5 4 L 17 4 L 17 20 L 5 20 Z M 8 2 L 19 2 L 19 18 M 8 12 L 14 12 M 11 9 L 11 15" },
            ["portal"] = new Def { Path = "E 12 12 6 9 E 12 12 2.5 5" },
            ["clock"] = new Def { Path = "O 12 12 9 M 12 7 L 12 12 L 15 14" },
            ["pause"] = new Def { Path = "M 9 5 L 9 19 M 15 5 L 15 19" },
            ["refresh"] = new Def { Path = "M 20 11 C 20 6.6 16.4 3 12 3 C 7.6 3 4 6.6 4 11 C 4 15.4 7.6 19 12 19 C 14.2 19 16.2 18.1 17.7 16.7 M 20 4 L 20 11 L 13 11" },
            ["shield"] = new Def { Path = "M 12 3 L 20 6 L 20 12 C 20 17 16 20 12 21 C 8 20 4 17 4 12 L 4 6 Z" },
            ["horse"] = new Def { Path = "M 6 20 L 6 14 L 4 11 L 8 5 L 14 6 L 18 10 L 16 12 L 13 11 L 13 20" },
            ["bow"] = new Def { Path = "M 6 3 C 14 6 14 18 6 21 M 6 3 L 6 21 M 6 12 L 20 12 M 16 9 L 20 12 L 16 15" },
            ["orb"] = new Def { Path = "O 12 9 5 M 8 21 L 12 14 L 16 21" },
            ["cross"] = new Def { Path = "M 10 3 L 14 3 L 14 10 L 21 10 L 21 14 L 14 14 L 14 21 L 10 21 L 10 14 L 3 14 L 3 10 L 10 10 Z" },
            ["pick"] = new Def { Path = "M 3 21 L 14 10 M 14 5 C 17 3 20 4 21 5 C 20 6 19 9 21 12 C 17 11 15 8 14 5 Z" },
            ["hammer"] = new Def { Path = "M 4 21 L 12 13 M 9 8 L 14 3 L 21 10 L 16 15 Z" },
            ["dagger"] = new Def { Path = "M 12 2 L 14.5 14 L 9.5 14 Z M 7 14 L 17 14 M 12 14 L 12 21" },
            ["wing"] = new Def { Path = "M 3 14 C 7 6 14 4 21 5 C 17 8 15 12 14 17 C 11 15 7 14 3 14 Z" },
            ["star"] = new Def { Path = "M 12 2 L 15 9 L 22 10 L 17 15 L 19 22 L 12 18 L 5 22 L 7 15 L 2 10 L 9 9 Z" },
            ["poison"] = new Def { Path = "M 12 3 C 16 9 18 12 18 15 C 18 18.3 15.3 21 12 21 C 8.7 21 6 18.3 6 15 C 6 12 8 9 12 3 Z M 9 15 L 15 15" },
            ["spike"] = new Def { Path = "M 3 20 L 7 10 L 10 16 L 12 4 L 14 16 L 17 10 L 21 20 Z" },
            ["weak"] = new Def { Path = "M 6 12 L 18 12 M 12 18 L 6 12 L 12 6" },
            ["push"] = new Def { Path = "M 4 12 L 18 12 M 13 6 L 19 12 L 13 18 M 21 5 L 21 19" },
            ["anchor"] = new Def { Path = "O 12 5 2 M 12 7 L 12 21 M 5 13 C 5 18 9 21 12 21 C 15 21 19 18 19 13 M 8 11 L 16 11" },
            ["mirror"] = new Def { Path = "M 12 3 L 12 21 M 9 7 L 4 12 L 9 17 M 15 7 L 20 12 L 15 17" },
            ["eye"] = new Def { Path = "M 2 12 C 5 6 19 6 22 12 C 19 18 5 18 2 12 Z O 12 12 3" },
            ["flame"] = new Def { Path = "M 12 2 C 16 7 18 10 17 15 C 16 19 14 21 12 21 C 9 21 7 19 7 15 C 7 12 9 10 10 7 C 11 10 12 11 13 11 C 13 8 12 5 12 2 Z", Fill = true },
            ["warn"] = new Def { Path = "M 12 3 L 22 20 L 2 20 Z M 12 9 L 12 14 M 12 17 L 12 17.5" },
            ["check"] = new Def { Path = "M 5 12 L 10 17 L 19 7" },
            ["x"] = new Def { Path = "M 6 6 L 18 18 M 18 6 L 6 18" },
        };

        struct Op { public char C; public float A, B, C2, D, E, F; }
        static readonly Dictionary<string, Op[]> parsed = new Dictionary<string, Op[]>();

        public static bool Has(string kind) => kind != null && Defs.ContainsKey(kind);
        public static IEnumerable<string> Keys => Defs.Keys;

        static Op[] Parse(string kind)
        {
            if (parsed.TryGetValue(kind, out var ops)) return ops;
            var t = Defs[kind].Path.Split(' ');
            var list = new List<Op>();
            int i = 0;
            float N() => float.Parse(t[i++], System.Globalization.CultureInfo.InvariantCulture);
            while (i < t.Length)
            {
                char c = t[i++][0];
                var op = new Op { C = c };
                switch (c)
                {
                    case 'M': case 'L': op.A = N(); op.B = N(); break;
                    case 'C': op.A = N(); op.B = N(); op.C2 = N(); op.D = N(); op.E = N(); op.F = N(); break;
                    case 'O': op.A = N(); op.B = N(); op.C2 = N(); break;
                    case 'E': op.A = N(); op.B = N(); op.C2 = N(); op.D = N(); break;
                }
                list.Add(op);
            }
            ops = list.ToArray();
            parsed[kind] = ops;
            return ops;
        }

        /// <summary>Draws an icon into rect (kept square and centred) with the given colour.</summary>
        public static void Draw(Painter2D p, string kind, Rect rect, Color color, float weight = 2f)
        {
            if (!Has(kind) || rect.width < 1f || rect.height < 1f) return;
            float s = Mathf.Min(rect.width, rect.height) / 24f;
            var o = new Vector2(rect.x + (rect.width - 24f * s) * 0.5f, rect.y + (rect.height - 24f * s) * 0.5f);
            var ops = Parse(kind);
            var def = Defs[kind];
            if (def.Fill)
            {
                p.fillColor = new Color(color.r, color.g, color.b, color.a * 0.4f);
                Trace(p, ops, o, s);
                p.Fill();
            }
            p.strokeColor = color;
            p.lineWidth = Mathf.Max(1f, weight * s);
            p.lineCap = LineCap.Round;
            p.lineJoin = LineJoin.Round;
            Trace(p, ops, o, s);
            p.Stroke();
        }

        static void Trace(Painter2D p, Op[] ops, Vector2 o, float s)
        {
            p.BeginPath();
            Vector2 P(float x, float y) => new Vector2(o.x + x * s, o.y + y * s);
            foreach (var op in ops)
            {
                switch (op.C)
                {
                    case 'M': p.MoveTo(P(op.A, op.B)); break;
                    case 'L': p.LineTo(P(op.A, op.B)); break;
                    case 'C': p.BezierCurveTo(P(op.A, op.B), P(op.C2, op.D), P(op.E, op.F)); break;
                    case 'Z': p.ClosePath(); break;
                    case 'O': Ellipse(p, P(op.A, op.B), op.C2 * s, op.C2 * s); break;
                    case 'E': Ellipse(p, P(op.A, op.B), op.C2 * s, op.D * s); break;
                }
            }
        }

        static void Ellipse(Painter2D p, Vector2 c, float rx, float ry)
        {
            const float k = 0.5523f;
            p.MoveTo(new Vector2(c.x + rx, c.y));
            p.BezierCurveTo(new Vector2(c.x + rx, c.y + ry * k), new Vector2(c.x + rx * k, c.y + ry), new Vector2(c.x, c.y + ry));
            p.BezierCurveTo(new Vector2(c.x - rx * k, c.y + ry), new Vector2(c.x - rx, c.y + ry * k), new Vector2(c.x - rx, c.y));
            p.BezierCurveTo(new Vector2(c.x - rx, c.y - ry * k), new Vector2(c.x - rx * k, c.y - ry), new Vector2(c.x, c.y - ry));
            p.BezierCurveTo(new Vector2(c.x + rx * k, c.y - ry), new Vector2(c.x + rx, c.y - ry * k), new Vector2(c.x + rx, c.y));
            p.ClosePath();
        }
    }

    /// <summary>A drawn icon element. Colour: Tint if set, else the inherited text colour.</summary>
    public sealed class Icon : VisualElement
    {
        string kind;
        Color? tint;
        public string Kind { get => kind; set { if (kind == value) return; kind = value; MarkDirtyRepaint(); } }
        public Color? Tint { get => tint; set { tint = value; MarkDirtyRepaint(); } }

        public Icon(string kind, float size = 0f)
        {
            this.kind = kind;
            pickingMode = PickingMode.Ignore;
            AddToClassList("icon");
            if (size > 0f) { style.width = size; style.height = size; style.flexShrink = 0; }
            generateVisualContent += ctx => Icons.Draw(ctx.painter2D, this.kind, contentRect, tint ?? resolvedStyle.color);
        }
    }

    /// <summary>A row of a drawn icon and a text label (chips, gauges, cost badges).</summary>
    public sealed class IconLabel : VisualElement
    {
        public readonly Icon Icon;
        public readonly Label Label;
        public string text { get => Label.text; set => Label.text = value; }

        public IconLabel(string kind, string text = "", float iconSize = 0f)
        {
            pickingMode = PickingMode.Ignore;
            AddToClassList("icon-label");
            Icon = new Icon(kind, iconSize);
            Label = new Label(text) { pickingMode = PickingMode.Ignore };
            Add(Icon);
            Add(Label);
        }
    }
}
