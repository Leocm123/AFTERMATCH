using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.Runtime.Versioning;

namespace ChestCounter;

/// <summary>
/// Draws the in-game overlay as a picture with per-pixel transparency (GDI+): smooth shapes, a translucent card, soft
/// shadows behind the figures. <see cref="NativeOverlay"/> shows it with UpdateLayeredWindow.
/// <list type="bullet">
/// <item>"hud": a broadcast scoreboard, no background. The total with the chest, the first goal underlining it, the goals
/// and the facts in small capitals, all with a soft shadow; a red dot while a match is in progress.</item>
/// <item>"classic" (the "Panel"): a dark glass card. The total under a small title, the facts in columns, the goals as thin
/// bars; an "in a match" tag while a match is in progress.</item>
/// <item>"clean" / "stack": outlined figures like the game's, no goals, on one line or one fact per line.</item>
/// </list>
/// Chests are only counted once a match is over (its replay can be read only then): during the match the overlays just
/// say that one is in progress.
/// </summary>
[SupportedOSPlatform("windows")]
internal static class OverlayRenderer
{
    /// <summary>What to draw, once measured. The window never shrinks while the look stays the same, so it is drawn at a
    /// width that can be larger than <see cref="Width"/>.</summary>
    public sealed class Plan : IDisposable
    {
        public int Width, Height;

        /// <summary>The padlock's area (unlocked only), in window coordinates, for the given width.</summary>
        public Func<int, Rectangle> Lock = _ => Rectangle.Empty;

        public Action<Graphics, int> Draw = (_, _) => { };

        private readonly List<IDisposable> _owned = new();

        /// <summary>A line of text as a shape, its baseline at y = 0 and its ink starting at x = <see cref="Run.Left"/>.</summary>
        public Run Text(string text, Face f)
        {
            if (f.Upper)
            {
                text = text.ToUpper(L.Culture);
            }
            // Winding: Bahnschrift draws some glyphs with overlapping outlines (the "4"), which the default fill would cut out.
            var path = new GraphicsPath(FillMode.Winding);
            _owned.Add(path);
            var ascent = f.Px * f.Family.GetCellAscent(f.Style) / f.Family.GetEmHeight(f.Style);
            if (f.Tracking <= 0)
            {
                path.AddString(text, f.Family, (int)f.Style, f.Px, new PointF(0, -ascent), Format);
            }
            else
            {
                // Letter spacing: one glyph at a time.
                using var font = new Font(f.Family, f.Px, f.Style, GraphicsUnit.Pixel);
                var x = 0f;
                var e = StringInfo.GetTextElementEnumerator(text);
                while (e.MoveNext())
                {
                    var ch = e.GetTextElement();
                    path.AddString(ch, f.Family, (int)f.Style, f.Px, new PointF(x, -ascent), Format);
                    x += Measurer.MeasureString(ch, font, PointF.Empty, Format).Width + f.Tracking;
                }
            }
            if (f.Italic)
            {
                using var lean = new Matrix(1, 0, -0.21f, 1, 0, 0);
                path.Transform(lean);
            }
            return new Run(path);
        }

        /// <summary>Height of the digits (from the baseline to their top) in this face.</summary>
        public float DigitHeight(Face f) => Text("0", f with { Italic = false }).Bounds.Height;

        public void Dispose()
        {
            foreach (var o in _owned)
            {
                o.Dispose();
            }
            _owned.Clear();
        }
    }

    public sealed class Run
    {
        public readonly GraphicsPath Path;
        public readonly RectangleF Bounds;
        public float Left => Bounds.Left;
        public float Width => Bounds.Width;

        public Run(GraphicsPath path)
        {
            Path = path;
            Bounds = path.PointCount > 0 ? path.GetBounds() : RectangleF.Empty;
        }
    }

    public sealed record Face(FontFamily Family, FontStyle Style, float Px, float Tracking = 0, bool Italic = false, bool Upper = false);

    private enum Fx { None, Halo, Outline, OutlineThin }

    public static Plan Layout(OverlayView v, string style, float scale, bool locked) => style switch
    {
        "classic" => Panel(v, scale, locked),
        "clean" => Clean(v, scale, locked, stacked: false),
        "stack" => Clean(v, scale, locked, stacked: true),
        _ => Hud(v, scale, locked),
    };

    // ---- What is shown --------------------------------------------------------------------------------------------

    private sealed record Fact(string Label, string Value, bool Treasure = false);

    /// <summary>The small facts under the total: last match, session, squad (when shown), treasures, run.</summary>
    private static List<Fact> Facts(OverlayView v)
    {
        var facts = v.Facts != null
            ? v.Facts.Select(f => new Fact(f.Label, f.Value, f.Treasure)).ToList()
            : new List<Fact>
            {
                new(L.T("Dernière", "Last", "Última", "Última"), v.Last ?? "—"),
                new(L.T("Session", "Session", "Sesión", "Sessão"), v.Session),
            };
        if (v.Facts == null && v.Squad != null)
        {
            facts.Add(new(OverlayModel.SquadLabel, v.Squad));
        }
        if (v.Facts == null && !TreasureCatalog.HuntOver) // no treasures to find once the hunt is over
        {
            facts.Add(new(L.T("Trésors", "Treasures", "Tesoros", "Tesouros"), v.Treasures, Treasure: true));
        }
        if (v.Run != null)
        {
            facts.Add(new(OverlayModel.RunLabel, v.Run));
        }
        return facts;
    }

    /// <summary>The clean looks keep only the main facts: no squad, no goals.</summary>
    private static List<Fact> CleanFacts(OverlayView v) => Facts(v).Where(f => f.Label != OverlayModel.SquadLabel).ToList();

    /// <summary>The figures of the match in progress are readable (its chests are already in the total). Rare: the replay
    /// can usually be read only once the match is over.</summary>
    private static bool LiveFigures(OverlayView v) => v.CurrentLive && v.Current is { } cur && cur != "…";

    /// <summary>The big figure(s): the chests (or eliminations) total, and the eliminations one next to it with both.</summary>
    private static List<(bool Kills, string Value)> Totals(OverlayView v)
    {
        var list = new List<(bool, string)> { (v.Kills, v.Total) };
        if (v.KillsTotal is { } k)
        {
            list.Add((true, k));
        }
        return list;
    }

    // ---- Colors and faces -----------------------------------------------------------------------------------------

    private static readonly Color Ink = Color.FromArgb(11, 15, 24);
    private static readonly Color Red = Color.FromArgb(255, 59, 48);
    private static readonly Color Green = Color.FromArgb(63, 220, 138);
    private static readonly Color Violet = Color.FromArgb(214, 190, 255);
    private static readonly Color White = Color.White;
    private static Color Rgb((byte R, byte G, byte B) c, int alpha = 255) => Color.FromArgb(alpha, c.R, c.G, c.B);
    private static Color Hex(int rgb, int alpha = 255) => Color.FromArgb(alpha, (rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255);
    private static Color Accent => Rgb(Themes.Current.Accent);
    private static Color Deep => Rgb(Themes.Current.AccentDeep);

    private static FontFamily? _condensed, _regular, _semiBold, _semiCondensed;

    private static FontFamily Family(ref FontFamily? cache, string name)
    {
        if (cache == null)
        {
            try
            {
                cache = new FontFamily(name);
            }
            catch (ArgumentException)
            {
                cache = new FontFamily(GenericFontFamilies.SansSerif); // Windows without Bahnschrift
            }
        }
        return cache;
    }

    private static FontFamily Condensed => Family(ref _condensed, "Bahnschrift Condensed");
    private static FontFamily Regular => Family(ref _regular, "Bahnschrift");
    private static FontFamily SemiBold => Family(ref _semiBold, "Bahnschrift SemiBold");
    private static FontFamily SemiCondensed => Family(ref _semiCondensed, "Bahnschrift SemiCondensed");

    private static readonly StringFormat Format = MakeFormat();

    private static StringFormat MakeFormat()
    {
        var f = (StringFormat)StringFormat.GenericTypographic.Clone();
        f.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces | StringFormatFlags.NoWrap;
        return f;
    }

    private static readonly Graphics Measurer = MakeMeasurer();

    private static Graphics MakeMeasurer()
    {
        var g = Graphics.FromImage(new Bitmap(1, 1));
        g.TextRenderingHint = TextRenderingHint.AntiAlias; // unhinted widths, like the shapes drawn
        return g;
    }

    // ---- HUD: broadcast scoreboard --------------------------------------------------------------------------------

    private static Plan Hud(OverlayView v, float s, bool locked)
    {
        var plan = new Plan();
        float S(double px) => (float)(px * s);
        var big = new Face(Condensed, FontStyle.Bold, S(52));
        var num = new Face(Regular, FontStyle.Bold, S(16));
        var cap = new Face(SemiBold, FontStyle.Regular, S(13), Tracking: S(1.55), Upper: true);
        var pad = S(12);
        var reserve = S(26); // the padlock, on the left (kept when locked: the width does not change)
        var dot = S(10);

        // [•] [chest] 198   [crosshair] 37
        var totals = Totals(v).Select(t => (t.Kills, Run: plan.Text(t.Value, big))).ToList();
        float IconW(bool kills) => kills ? S(44) : S(50);
        float IconH(bool kills) => kills ? IconW(true) * 26 / 30 : IconW(false) * 40 / 48;
        var topW = dot + S(8) + totals.Sum(t => IconW(t.Kills) + S(10) + t.Run.Width) + (totals.Count - 1) * S(18);
        var digitH = plan.DigitHeight(big);
        var topH = Math.Max(totals.Max(t => IconH(t.Kills)), digitH);

        // "46/80 DAY · 73/400 WEEK" and "LAST 14 · SESSION 46 · SQUAD 263"
        var sep = plan.Text("·", cap);
        var goals = v.Goals ?? [];
        var goalLine = new List<Seg>();
        foreach (var g in goals)
        {
            if (goalLine.Count > 0) goalLine.Add(Seg.Of(sep, Color.FromArgb(150, 255, 255, 255), S(8), S(8)));
            goalLine.Add(Seg.Of(plan.Text(g.Numbers, num), g.Done ? Green : White, 0, S(5)));
            goalLine.Add(Seg.Of(plan.Text(g.Short, cap), Hex(0xE3EBF7), 0, 0));
        }
        var factLine = new List<Seg>();
        foreach (var f in Facts(v))
        {
            if (factLine.Count > 0) factLine.Add(Seg.Of(sep, Color.FromArgb(150, 255, 255, 255), S(8), S(8)));
            if (f.Treasure)
            {
                factLine.Add(Seg.Shape(S(13), S(5), (g, x, baseline) => Star(g, x + S(6.5f), baseline - S(5.5f), S(6.5f), Violet)));
                factLine.Add(Seg.Of(plan.Text(f.Value, num), Violet, 0, 0));
            }
            else
            {
                factLine.Add(Seg.Of(plan.Text(f.Label, cap), Hex(0xE3EBF7), 0, S(5)));
                factLine.Add(Seg.Of(plan.Text(f.Value, num), White, 0, 0));
            }
        }
        var lineH = S(21);
        var numH = plan.DigitHeight(num);
        var blockW = Math.Max(topW, Math.Max(Seg.Width(goalLine), Seg.Width(factLine)));
        if (goals.Count > 0)
        {
            blockW = Math.Max(blockW, S(250));
        }
        var barTop = pad + topH + S(8);
        var goalsTop = barTop + S(5) + S(5);
        var factsTop = goals.Count > 0 ? goalsTop + lineH : pad + topH + S(4);
        plan.Width = (int)Math.Ceiling(pad + reserve + blockW + pad);
        plan.Height = (int)Math.Ceiling(factsTop + lineH + pad - S(4));
        plan.Lock = w => locked ? Rectangle.Empty : new Rectangle((int)S(4), 0, (int)reserve, plan.Height);

        plan.Draw = (g, w) =>
        {
            Prepare(g);
            if (!locked)
            {
                Backdrop(g, w, plan.Height, s);
                Padlock(g, new RectangleF(S(4), 0, reserve, plan.Height), Hex(0xC8CCD8));
            }
            var right = w - pad;
            var mid = pad + topH / 2;
            var baseline = mid + digitH / 2;
            var x = right;
            for (var i = totals.Count - 1; i >= 0; i--)
            {
                var (kills, run) = totals[i];
                x -= run.Width;
                Draw(g, run, x, baseline, i == 0 && LiveFigures(v) ? Accent : White, Fx.Halo, s);
                x -= S(10) + IconW(kills);
                if (kills)
                {
                    Crosshair(g, x, mid - IconH(true) / 2, IconW(true), Accent);
                }
                else
                {
                    Chest(g, x, mid - IconH(false) / 2, IconW(false), shadow: true);
                }
                x -= S(18);
            }
            if (v.CurrentLive)
            {
                // A match is in progress (its chests will be counted at the end): only the red dot says so.
                Dot(g, x + S(18) - S(8) - dot / 2, mid, dot, S(2), glow: true);
            }
            if (goals.Count > 0)
            {
                var first = goals[0];
                Underline(g, new RectangleF(right - blockW, barTop, blockW, S(5)), first.Percent, first.Done, s);
                Seg.DrawLine(g, goalLine, right - Seg.Width(goalLine), goalsTop + (lineH + numH) / 2, Fx.Halo, s);
            }
            Seg.DrawLine(g, factLine, right - Seg.Width(factLine), factsTop + (lineH + numH) / 2, Fx.Halo, s);
        };
        return plan;
    }

    /// <summary>The goal under the total: a thin bar with a soft shadow, filled in the theme's gradient (green once done).</summary>
    private static void Underline(Graphics g, RectangleF r, int percent, bool done, float s)
    {
        using var track = Round(r, r.Height / 2);
        foreach (var (w, a) in new[] { (6f, 30), (3.5f, 60), (1.6f, 110) })
        {
            using var pen = new Pen(Color.FromArgb(a, 0, 0, 0), w * s) { LineJoin = LineJoin.Round };
            var st = g.Save();
            g.TranslateTransform(0, s);
            g.DrawPath(pen, track);
            g.Restore(st);
        }
        using (var b = new SolidBrush(Color.FromArgb(72, 255, 255, 255)))
        {
            g.FillPath(b, track);
        }
        var fillW = r.Width * Math.Clamp(percent, 0, 100) / 100f;
        if (fillW <= 0)
        {
            return;
        }
        var state = g.Save();
        g.SetClip(track);
        using (Brush b = done ? new SolidBrush(Green) : Horizontal(r.Left, r.Right, Deep, Accent))
        {
            g.FillRectangle(b, r.Left, r.Top, fillW, r.Height);
        }
        g.Restore(state);
    }

    // ---- Panel: dark glass card -----------------------------------------------------------------------------------

    private static Plan Panel(OverlayView v, float s, bool locked)
    {
        var plan = new Plan();
        float S(double px) => (float)(px * s);
        var margin = S(8); // room for the card's shadow
        var padX = S(14);
        var kick = new Face(SemiBold, FontStyle.Regular, S(10.5), Tracking: S(1.5), Upper: true);
        var big = new Face(Condensed, FontStyle.Bold, S(40));
        var factLabel = new Face(SemiBold, FontStyle.Regular, S(9.5), Tracking: S(1), Upper: true);
        var factValue = new Face(Regular, FontStyle.Bold, S(17));
        var goalLabel = new Face(SemiBold, FontStyle.Regular, S(10.5), Tracking: S(.85), Upper: true);
        var goalNum = new Face(Regular, FontStyle.Bold, S(13));
        var tagFace = new Face(Regular, FontStyle.Bold, S(11), Tracking: S(1.1), Upper: true);

        // Top: [chest] CHESTS / 198   ([crosshair] ELIMINATIONS / 37)          (• IN A MATCH)
        float IconW(bool kills) => kills ? S(40) : S(46);
        float IconH(bool kills) => kills ? IconW(true) * 26 / 30 : IconW(false) * 40 / 48;
        var blocks = Totals(v).Select(t => (t.Kills, Title: plan.Text(t.Kills ? OverlayModel.KillsTitle : OverlayModel.ChestsTitle, kick), Value: plan.Text(t.Value, big))).ToList();
        var bigH = plan.DigitHeight(big);
        var kickH = plan.DigitHeight(kick);
        var textH = kickH + S(6) + bigH;
        var topH = Math.Max(blocks.Max(b => IconH(b.Kills)), textH);
        var topW = blocks.Sum(b => IconW(b.Kills) + S(11) + Math.Max(b.Title.Width, b.Value.Width)) + (blocks.Count - 1) * S(20);
        var tag = v.CurrentLive ? plan.Text(OverlayModel.InMatchLabel, tagFace) : null;
        var tagW = tag == null ? 0 : S(8) + S(6) + S(6) + tag.Width + S(8);
        var lockW = locked ? 0 : S(26);
        var topNeed = topW + (tagW > 0 ? S(16) + tagW : 0) + lockW;

        // Facts in columns.
        var facts = Facts(v).Select(f => (f.Treasure, Label: plan.Text(f.Label, factLabel), Value: plan.Text(f.Value, factValue))).ToList();
        var colW = facts.Select(f => Math.Max(f.Label.Width, f.Value.Width + (f.Treasure ? S(15) : 0))).ToList();
        var factsNeed = colW.Sum() + Math.Max(0, facts.Count - 1) * S(14);
        var factLabelH = plan.DigitHeight(factLabel);
        var factValueH = plan.DigitHeight(factValue);

        // Goals: LABEL [bar] 46/80
        var goals = (v.Goals ?? []).Select(g => (g, Label: plan.Text(g.Short, goalLabel), Num: plan.Text(g.Numbers, goalNum))).ToList();
        var labelCol = Math.Max(S(52), goals.Count == 0 ? 0 : goals.Max(g => g.Label.Width));
        var numCol = Math.Max(S(46), goals.Count == 0 ? 0 : goals.Max(g => g.Num.Width));
        var goalsNeed = goals.Count == 0 ? 0 : labelCol + S(8) + S(110) + S(8) + numCol;
        var goalNumH = plan.DigitHeight(goalNum);
        var goalLabelH = plan.DigitHeight(goalLabel);
        var tagH = plan.DigitHeight(tagFace);

        var innerW = Math.Max(S(272), Math.Max(topNeed, Math.Max(factsNeed, goalsNeed)));
        var cardW = innerW + 2 * padX;
        var factsTop = S(12) + topH + S(11);
        var factsH = S(9) + factLabelH + S(6) + factValueH + S(2);
        var goalRowH = S(16);
        var goalsTop = factsTop + factsH + S(10);
        var cardH = (goals.Count == 0 ? factsTop + factsH : goalsTop + goals.Count * goalRowH + (goals.Count - 1) * S(7)) + S(13);
        plan.Width = (int)Math.Ceiling(cardW + 2 * margin);
        plan.Height = (int)Math.Ceiling(cardH + 2 * margin);
        plan.Lock = w => locked ? Rectangle.Empty : new Rectangle((int)(w - margin - padX - S(22)), (int)(margin + S(12) + (topH - S(22)) / 2), (int)S(22), (int)S(22));

        plan.Draw = (g, w) =>
        {
            Prepare(g);
            var cw = w - 2 * margin;
            var card = new RectangleF(margin, margin, cw, cardH);
            using var shape = Round(card, S(14));
            // A soft shadow under the card, then the glass, its border and the theme's stripe on the left.
            for (var i = 3; i >= 1; i--)
            {
                using var halo = Round(RectangleF.Inflate(card, i * S(1.6f), i * S(1.6f)) with { Y = card.Y - i * S(1.6f) + S(2) }, S(14) + i * S(1.6f));
                using var b = new SolidBrush(Color.FromArgb(16, 0, 0, 0));
                g.FillPath(b, halo);
            }
            using (var b = new SolidBrush(Color.FromArgb(190, 9, 12, 19)))
            {
                g.FillPath(b, shape);
            }
            var state = g.Save();
            g.SetClip(shape);
            using (var b = Vertical(card.Top, card.Bottom, (0, Accent), (1, Deep)))
            {
                g.FillRectangle(b, card.Left, card.Top, S(3), card.Height);
            }
            g.Restore(state);
            using (var pen = new Pen(Color.FromArgb(26, 255, 255, 255), Math.Max(1, s)))
            {
                g.DrawPath(pen, shape);
            }

            var left = card.Left + padX;
            var right = card.Right - padX;
            var top = card.Top + S(12);
            var mid = top + topH / 2;
            var x = left;
            for (var i = 0; i < blocks.Count; i++)
            {
                var b = blocks[i];
                if (b.Kills)
                {
                    Crosshair(g, x, mid - IconH(true) / 2, IconW(true), Accent);
                }
                else
                {
                    Chest(g, x, mid - IconH(false) / 2, IconW(false), shadow: false);
                }
                var tx = x + IconW(b.Kills) + S(11);
                var textTop = mid - textH / 2;
                Draw(g, b.Title, tx, textTop + kickH, Hex(0x9FB0C8), Fx.None, s);
                Draw(g, b.Value, tx, textTop + kickH + S(6) + bigH, i == 0 && LiveFigures(v) ? Accent : White, Fx.None, s);
                x = tx + Math.Max(b.Title.Width, b.Value.Width) + S(20);
            }
            if (!locked)
            {
                Padlock(g, new RectangleF(right - S(22), mid - S(11), S(22), S(22)), Hex(0xD2D8E4));
            }
            if (tag != null)
            {
                // "• IN A MATCH": the chests of a match are counted when it is over.
                var tr = right - lockW - tagW;
                var pill = new RectangleF(tr, mid - S(10), tagW, S(20));
                using var p = Round(pill, S(10));
                using (var b = new SolidBrush(Color.FromArgb(46, Red)))
                {
                    g.FillPath(b, p);
                }
                using (var pen = new Pen(Color.FromArgb(153, Red), Math.Max(1, s)))
                {
                    g.DrawPath(pen, p);
                }
                Dot(g, tr + S(8) + S(3), mid, S(6), 0, glow: false);
                Draw(g, tag, tr + S(8) + S(6) + S(6), mid + tagH / 2, White, Fx.None, s);
            }

            // Facts, spread over the width under a thin line.
            using (var pen = new Pen(Color.FromArgb(23, 255, 255, 255), Math.Max(1, s)))
            {
                g.DrawLine(pen, left, card.Top + factsTop - S(0.5f), right, card.Top + factsTop - S(0.5f));
            }
            var gap = facts.Count > 1 ? (right - left - colW.Sum()) / (facts.Count - 1) : 0;
            var fx = left;
            var labelBase = card.Top + factsTop + S(9) + factLabelH;
            var valueBase = labelBase + S(6) + factValueH;
            for (var i = 0; i < facts.Count; i++)
            {
                var f = facts[i];
                Draw(g, f.Label, fx, labelBase, Hex(0x8796AD), Fx.None, s);
                if (f.Treasure)
                {
                    Star(g, fx + S(6), valueBase - factValueH / 2, S(6), Violet);
                    Draw(g, f.Value, fx + S(15), valueBase, Violet, Fx.None, s);
                }
                else
                {
                    Draw(g, f.Value, fx, valueBase, White, Fx.None, s);
                }
                fx += colW[i] + gap;
            }

            // Goals: label | bar | numbers.
            var y = card.Top + goalsTop;
            foreach (var (goal, label, number) in goals)
            {
                var rowMid = y + goalRowH / 2;
                Draw(g, label, left, rowMid + goalLabelH / 2, Hex(0x9FB0C8), Fx.None, s);
                Draw(g, number, right - number.Width, rowMid + goalNumH / 2, goal.Done ? Green : White, Fx.None, s);
                var bar = new RectangleF(left + labelCol + S(8), rowMid - S(3), right - numCol - S(8) - (left + labelCol + S(8)), S(6));
                using var track = Round(bar, S(3));
                using (var b = new SolidBrush(Color.FromArgb(31, 255, 255, 255)))
                {
                    g.FillPath(b, track);
                }
                var fillW = bar.Width * Math.Clamp(goal.Percent, 0, 100) / 100f;
                if (fillW > 0)
                {
                    using var done = Round(bar with { Width = Math.Max(fillW, bar.Height) }, S(3));
                    using Brush b = goal.Done ? new SolidBrush(Green) : Horizontal(bar.Left, bar.Right, Deep, Accent);
                    g.FillPath(b, done);
                }
                y += goalRowH + S(7);
            }
        };
        return plan;
    }

    // ---- Clean: outlined figures, one line or stacked -------------------------------------------------------------

    private static Plan Clean(OverlayView v, float s, bool locked, bool stacked)
    {
        var plan = new Plan();
        float S(double px) => (float)(px * s);
        var big = new Face(Condensed, FontStyle.Bold, S(31), Italic: true);
        var small = new Face(SemiCondensed, FontStyle.Bold, S(18), Italic: true);
        var pad = S(9);
        var reserve = S(26);
        var dot = S(9);
        float IconW(bool kills) => kills ? S(26) : S(30);
        float IconH(bool kills) => kills ? IconW(true) * 26 / 30 : IconW(false) * 40 / 48;

        var totals = Totals(v).Select(t => (t.Kills, Run: plan.Text(t.Value, big))).ToList();
        var totalsW = dot + S(7) + totals.Sum(t => IconW(t.Kills) + S(7) + t.Run.Width) + (totals.Count - 1) * S(16);
        var bigH = plan.DigitHeight(big);
        var smallH = plan.DigitHeight(small);
        var label = Rgb(Themes.Current.Label);
        List<Seg> FactSegs(Fact f) => f.Treasure
            ? [Seg.Shape(S(14), S(4), (g, x, b) => Star(g, x + S(7), b - smallH / 2, S(7), Hex(0xC49BFF))), Seg.Of(plan.Text(f.Value, small), Violet, 0, 0)]
            : [Seg.Of(plan.Text(f.Label, small), label, 0, S(6)), Seg.Of(plan.Text(f.Value, small), White, 0, 0)];
        var facts = CleanFacts(v).Select(FactSegs).ToList();
        var oneLine = facts.SelectMany((segs, i) => i == 0 ? segs : segs.Prepend(Seg.Shape(0, S(12), null))).ToList();
        var topH = Math.Max(bigH, totals.Max(t => IconH(t.Kills)));
        var lineH = S(23);
        float contentW, height;
        if (stacked)
        {
            contentW = Math.Max(totalsW, facts.Count == 0 ? 0 : facts.Max(Seg.Width));
            height = pad + topH + S(4) + facts.Count * lineH + pad - S(4);
        }
        else
        {
            contentW = totalsW + S(22) + Seg.Width(oneLine);
            height = pad + topH + S(3) + pad;
        }
        plan.Width = (int)Math.Ceiling(pad + reserve + contentW + pad + S(4));
        plan.Height = (int)Math.Ceiling(height);
        plan.Lock = w => locked ? Rectangle.Empty : new Rectangle((int)S(4), 0, (int)reserve, plan.Height);

        plan.Draw = (g, w) =>
        {
            Prepare(g);
            if (!locked)
            {
                Backdrop(g, w, plan.Height, s);
                Padlock(g, new RectangleF(S(4), 0, reserve, plan.Height), Hex(0xC8CCD8));
            }
            var right = w - pad - S(4); // italic glyphs lean right
            var mid = pad + topH / 2;
            var baseline = mid + bigH / 2;
            var x = right;
            if (!stacked)
            {
                Seg.DrawLine(g, oneLine, right - Seg.Width(oneLine), baseline, Fx.OutlineThin, s);
                x = right - Seg.Width(oneLine) - S(22);
            }
            for (var i = totals.Count - 1; i >= 0; i--)
            {
                var (kills, run) = totals[i];
                x -= run.Width;
                Draw(g, run, x, baseline, i == 0 && LiveFigures(v) ? Accent : White, Fx.Outline, s);
                x -= S(7) + IconW(kills);
                if (kills)
                {
                    Crosshair(g, x, mid - IconH(true) / 2, IconW(true), Accent);
                }
                else
                {
                    Chest(g, x, mid - IconH(false) / 2, IconW(false), shadow: false);
                }
                x -= S(16);
            }
            if (v.CurrentLive)
            {
                Dot(g, x + S(16) - S(7) - dot / 2, mid, dot, S(1.5f), glow: false);
            }
            if (stacked)
            {
                var y = pad + topH + S(4);
                foreach (var segs in facts)
                {
                    Seg.DrawLine(g, segs, right - Seg.Width(segs), y + (lineH + smallH) / 2, Fx.OutlineThin, s);
                    y += lineH;
                }
            }
        };
        return plan;
    }

    // ---- Pieces ---------------------------------------------------------------------------------------------------

    /// <summary>A piece of a line: text, or a small shape (the treasures' star), then a gap.</summary>
    private sealed record Seg(Run? Text, Color Color, float Before, float After, float ShapeWidth, Action<Graphics, float, float>? Paint)
    {
        public static Seg Of(Run text, Color color, float before, float after) => new(text, color, before, after, 0, null);
        public static Seg Shape(float width, float after, Action<Graphics, float, float>? paint) => new(null, Color.Empty, 0, after, width, paint);
        private float W => Text?.Width ?? ShapeWidth;

        public static float Width(List<Seg> segs) => segs.Count == 0 ? 0 : segs.Sum(x => x.Before + x.W + x.After) - segs[^1].After;

        public static void DrawLine(Graphics g, List<Seg> segs, float x, float baseline, Fx fx, float s)
        {
            foreach (var seg in segs)
            {
                x += seg.Before;
                if (seg.Text != null)
                {
                    OverlayRenderer.Draw(g, seg.Text, x, baseline, seg.Color, fx, s);
                }
                else
                {
                    seg.Paint?.Invoke(g, x, baseline);
                }
                x += seg.W + seg.After;
            }
        }
    }

    private static void Prepare(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.CompositingQuality = CompositingQuality.HighQuality;
    }

    /// <summary>Text drawn with its ink starting at <paramref name="x"/>, on <paramref name="baseline"/>.</summary>
    private static void Draw(Graphics g, Run r, float x, float baseline, Color color, Fx fx, float s)
    {
        var state = g.Save();
        g.TranslateTransform(x - r.Left, baseline);
        switch (fx)
        {
            case Fx.Halo:
                HaloPath(g, r.Path, s);
                break;
            case Fx.Outline:
            case Fx.OutlineThin:
                using (var pen = new Pen(Ink, fx == Fx.Outline ? 3.4f * s : Math.Max(2f, 2.4f * s)) { LineJoin = LineJoin.Round })
                {
                    var st = g.Save();
                    g.TranslateTransform(0, Math.Max(1, s)); // one pixel of drop shadow, like the game's figures
                    g.DrawPath(pen, r.Path);
                    g.Restore(st);
                    g.DrawPath(pen, r.Path);
                }
                break;
        }
        using (var b = new SolidBrush(color))
        {
            g.FillPath(b, r.Path);
        }
        g.Restore(state);
    }

    private static readonly (float Width, int Alpha)[] HaloSteps = { (12f, 14), (8.5f, 22), (6f, 36), (3.8f, 70), (2.2f, 150) };

    /// <summary>A soft dark shadow around a shape (wide strokes, more and more opaque near the shape): readable on a
    /// bright sky without the thick outline.</summary>
    private static void HaloPath(Graphics g, GraphicsPath p, float s)
    {
        foreach (var (w, a) in HaloSteps)
        {
            using var pen = new Pen(Color.FromArgb(a, 0, 0, 0), w * s) { LineJoin = LineJoin.Round };
            g.DrawPath(pen, p);
        }
        var st = g.Save();
        g.TranslateTransform(0, s);
        using (var b = new SolidBrush(Color.FromArgb(110, 0, 0, 0)))
        {
            g.FillPath(b, p);
        }
        g.Restore(st);
    }

    /// <summary>The unlocked overlay: a dark plate to grab it with the mouse.</summary>
    private static void Backdrop(Graphics g, int w, int h, float s)
    {
        using var p = Round(new RectangleF(0.5f, 0.5f, w - 1, h - 1), 12 * s);
        using (var b = new SolidBrush(Color.FromArgb(225, 28, 34, 48)))
        {
            g.FillPath(b, p);
        }
        using var pen = new Pen(Color.FromArgb(58, 66, 86), 1);
        g.DrawPath(pen, p);
    }

    /// <summary>An open padlock (click it to lock the overlay again).</summary>
    private static void Padlock(Graphics g, RectangleF r, Color color)
    {
        var w = Math.Min(r.Width, 22f * r.Width / 26f) * 0.6f;
        var h = w * 1.2f;
        var x = r.Left + (r.Width - w) / 2;
        var y = r.Top + (r.Height - h) / 2;
        var bodyTop = y + h * 0.45f;
        using (var pen = new Pen(color, w * 0.15f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            var x1 = x + w * 0.24f;
            var x2 = x + w * 0.76f;
            var rr = (x2 - x1) / 2;
            using var shackle = new GraphicsPath();
            shackle.AddLine(x1, bodyTop, x1, y + rr);
            shackle.AddArc(x1, y, 2 * rr, 2 * rr, 180, 180);
            shackle.AddLine(x2, y + rr, x2, y + rr + h * 0.08f); // open: the right leg stays out of the body
            g.DrawPath(pen, shackle);
        }
        using var body = Round(new RectangleF(x, bodyTop, w, h * 0.55f), w * 0.12f);
        using (var b = new SolidBrush(color))
        {
            g.FillPath(b, body);
        }
        using (var b = new SolidBrush(Color.FromArgb(28, 34, 48)))
        {
            g.FillEllipse(b, x + w / 2 - w * 0.09f, bodyTop + h * 0.2f, w * 0.18f, w * 0.18f);
        }
    }

    /// <summary>The red dot of a match in progress, ringed in dark, with an optional soft glow.</summary>
    private static void Dot(Graphics g, float cx, float cy, float d, float ring, bool glow)
    {
        if (glow)
        {
            for (var i = 3; i >= 1; i--)
            {
                using var b = new SolidBrush(Color.FromArgb(28, Red));
                var gd = d + i * d * 0.35f;
                g.FillEllipse(b, cx - gd / 2, cy - gd / 2, gd, gd);
            }
        }
        if (ring > 0)
        {
            using var b = new SolidBrush(Ink);
            g.FillEllipse(b, cx - d / 2 - ring, cy - d / 2 - ring, d + 2 * ring, d + 2 * ring);
        }
        using (var b = new SolidBrush(Red))
        {
            g.FillEllipse(b, cx - d / 2, cy - d / 2, d, d);
        }
    }

    /// <summary>
    /// The chest: a curved lid, gold bands, rim and lock plate, outlined in dark so it reads on any background.
    /// Drawn on a 48 × 40 grid, <paramref name="w"/> wide. Same drawing as the OBS page's (ReportWriter.ChestSvg).
    /// </summary>
    private static void Chest(Graphics g, float x, float y, float w, bool shadow)
    {
        var state = g.Save();
        g.TranslateTransform(x, y);
        g.ScaleTransform(w / 48f, w / 48f);
        using var lid = new GraphicsPath();
        lid.AddLine(5f, 20f, 5f, 16.5f);
        lid.AddBezier(5f, 16.5f, 5f, 9.5f, 13f, 5.5f, 24f, 5.5f);
        lid.AddBezier(24f, 5.5f, 35f, 5.5f, 43f, 9.5f, 43f, 16.5f);
        lid.AddLine(43f, 16.5f, 43f, 20f);
        lid.CloseFigure();
        using var body = Round(new RectangleF(5, 20, 38, 16), 3);
        using var rim = Round(new RectangleF(3.6f, 18.2f, 40.8f, 4.2f), 2.1f);
        using var plate = new GraphicsPath();
        plate.AddLine(19.5f, 17.5f, 28.5f, 17.5f);
        plate.AddLine(28.5f, 17.5f, 28.5f, 25f);
        plate.AddBezier(28.5f, 25f, 28.5f, 27.33f, 27f, 29.13f, 24f, 30.4f);
        plate.AddBezier(24f, 30.4f, 21f, 29.13f, 19.5f, 27.33f, 19.5f, 25f);
        plate.CloseFigure();

        if (shadow)
        {
            var st = g.Save();
            g.TranslateTransform(0, 1.6f);
            foreach (var (pw, a) in new[] { (8f, 26), (5f, 46), (3f, 80) })
            {
                using var pen = new Pen(Color.FromArgb(a, 0, 0, 0), pw) { LineJoin = LineJoin.Round };
                g.DrawPath(pen, lid);
                g.DrawPath(pen, body);
                g.DrawPath(pen, rim);
            }
            g.Restore(st);
        }
        using (var b = Vertical(20, 36, (0, Hex(0xB86A35)), (1, Hex(0x76391A))))
        {
            g.FillPath(b, body);
        }
        using (var b = Vertical(5.5f, 20, (0, Hex(0xE3914E)), (1, Hex(0xA65A2B))))
        {
            g.FillPath(b, lid);
        }
        // The bands, cut by the lid and the body, and a light reflection on the lid.
        var clip = g.Save();
        g.SetClip(lid);
        using (var b = Gold(0, 22))
        {
            g.FillRectangle(b, 10, 0, 5, 22);
            g.FillRectangle(b, 33, 0, 5, 22);
        }
        using (var pen = new Pen(Color.FromArgb(115, 255, 255, 255), 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            g.DrawBezier(pen, 11f, 9.5f, 14f, 7.6f, 18.5f, 6.6f, 24f, 6.6f);
        }
        g.Restore(clip);
        clip = g.Save();
        g.SetClip(body);
        using (var b = Gold(18, 38))
        {
            g.FillRectangle(b, 10, 18, 5, 20);
            g.FillRectangle(b, 33, 18, 5, 20);
        }
        using (var b = new SolidBrush(Color.FromArgb(46, 0, 0, 0)))
        {
            g.FillRectangle(b, 5f, 31f, 38f, 1.4f);
        }
        g.Restore(clip);
        using (var pen = new Pen(Ink, 2.6f) { LineJoin = LineJoin.Round })
        {
            g.DrawPath(pen, body);
            g.DrawPath(pen, lid);
        }
        using (var pen = new Pen(Ink, 2f) { LineJoin = LineJoin.Round })
        {
            using (var b = Gold(18.2f, 22.4f))
            {
                g.FillPath(b, rim);
            }
            g.DrawPath(pen, rim);
            using (var b = Gold(17.5f, 30.4f))
            {
                g.FillPath(b, plate);
            }
            g.DrawPath(pen, plate);
        }
        using (var b = new SolidBrush(Ink))
        {
            g.FillEllipse(b, 22.4f, 20.8f, 3.2f, 3.2f);
            g.FillPolygon(b, new[] { new PointF(23.2f, 23.4f), new PointF(24.8f, 23.4f), new PointF(25.3f, 26.6f), new PointF(22.7f, 26.6f) });
        }
        g.Restore(state);
    }

    /// <summary>A crosshair (eliminations): a ring and four ticks, outlined in dark. Drawn on a 30 × 26 grid.</summary>
    private static void Crosshair(Graphics g, float x, float y, float w, Color color)
    {
        var state = g.Save();
        g.TranslateTransform(x, y);
        g.ScaleTransform(w / 30f, w / 30f);
        void Strokes(Pen p)
        {
            g.DrawEllipse(p, 7f, 5f, 16f, 16f);
            g.DrawLine(p, 15f, 1f, 15f, 7f);
            g.DrawLine(p, 15f, 19f, 15f, 25f);
            g.DrawLine(p, 3f, 13f, 9f, 13f);
            g.DrawLine(p, 21f, 13f, 27f, 13f);
        }
        using (var p = new Pen(Ink, 5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            Strokes(p);
        }
        using (var p = new Pen(color, 2.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
        {
            Strokes(p);
        }
        g.Restore(state);
    }

    /// <summary>A five-pointed star (treasures), outlined in dark.</summary>
    private static void Star(Graphics g, float cx, float cy, float r, Color fill)
    {
        var pts = new PointF[10];
        for (var i = 0; i < 10; i++)
        {
            var a = -Math.PI / 2 + i * Math.PI / 5;
            var rr = i % 2 == 0 ? r : r * 0.45;
            pts[i] = new PointF(cx + (float)(rr * Math.Cos(a)), cy + (float)(rr * Math.Sin(a)));
        }
        using (var pen = new Pen(Ink, Math.Max(1.5f, r * 0.35f)) { LineJoin = LineJoin.Round })
        {
            g.DrawPolygon(pen, pts);
        }
        using var b = new SolidBrush(fill);
        g.FillPolygon(b, pts);
    }

    private static GraphicsPath Round(RectangleF r, float radius)
    {
        var p = new GraphicsPath();
        var d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
        if (d <= 0)
        {
            p.AddRectangle(r);
            return p;
        }
        p.AddArc(r.Left, r.Top, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Top, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    private static LinearGradientBrush Gold(float y0, float y1) => Vertical(y0, y1, (0, Hex(0xFFE88A)), (0.55f, Hex(0xF5C440)), (1, Hex(0xD4921A)));

    private static LinearGradientBrush Vertical(float y0, float y1, params (float Pos, Color Color)[] stops)
    {
        var b = new LinearGradientBrush(new PointF(0, y0), new PointF(0, Math.Max(y1, y0 + 0.01f)), stops[0].Color, stops[^1].Color) { WrapMode = WrapMode.TileFlipXY };
        if (stops.Length > 2)
        {
            b.InterpolationColors = new ColorBlend { Colors = stops.Select(x => x.Color).ToArray(), Positions = stops.Select(x => x.Pos).ToArray() };
        }
        return b;
    }

    private static LinearGradientBrush Horizontal(float x0, float x1, Color from, Color to) =>
        new(new PointF(x0, 0), new PointF(Math.Max(x1, x0 + 0.01f), 0), from, to) { WrapMode = WrapMode.TileFlipXY };
}
