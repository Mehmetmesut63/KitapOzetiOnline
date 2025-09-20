using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace KitapOzetiOnline.Data
{
    public static class CoverGenerator
    {
        public static async Task GenerateCoverAsync(string path, string title, string author)
        {
            const int W = 680, H = 1000;
            using var img = new Image<Rgba32>(W, H);

            var palette = new[]
            {
                Color.ParseHex("E6F0FF"), Color.ParseHex("F0F7FF"),
                Color.ParseHex("EEF7F1"), Color.ParseHex("FFF4EA"),
                Color.ParseHex("F7EEF7")
            };
            var bars = new[]
            {
                Color.ParseHex("0D6EFD"), Color.ParseHex("1B84F1"),
                Color.ParseHex("12A594"), Color.ParseHex("F59E0B"),
                Color.ParseHex("7C3AED")
            };
            int pick = Math.Abs(title.GetHashCode()) % palette.Length;
            var bg = palette[pick];
            var bar = bars[pick];

            img.Mutate(ctx =>
            {
                ctx.Fill(bg);
                ctx.Fill(bar, new Rectangle(0, 0, W, 240));                         // üst şerit
                ctx.Draw(Darken(bar, 0.25f), 8, new Rectangle(24, 24, W - 48, H - 48)); // kenarlık
            });

            // Font ailesi (TryGet; olmazsa ilk aile)
            FontFamily fam;
            if (!SystemFonts.TryGet("Segoe UI", out fam) && !SystemFonts.TryGet("Arial", out fam))
                fam = SystemFonts.Collection.Families.First();

            var titleFont = fam.CreateFont(42, FontStyle.Bold);
            var authorFont = fam.CreateFont(26, FontStyle.Italic);

            // RichTextOptions + KerningMode.Auto (Normal yok!)
            var titleOpts = new RichTextOptions(titleFont)
            {
                Origin = new PointF(40, 130),
                HorizontalAlignment = HorizontalAlignment.Left,
                WrappingLength = W - 80,
                KerningMode = KerningMode.Auto
            };
            var authorOpts = new RichTextOptions(authorFont)
            {
                Origin = new PointF(40, 300),
                HorizontalAlignment = HorizontalAlignment.Left,
                WrappingLength = W - 80,
                KerningMode = KerningMode.Auto
            };

            img.Mutate(ctx =>
            {
                ctx.DrawText(titleOpts, title, Color.White);
                ctx.DrawText(authorOpts, author, Color.FromRgb(60, 60, 60));
            });

            await img.SaveAsPngAsync(path);
        }

        private static Color Darken(Color color, float factor = 0.15f)
        {
            var p = color.ToPixel<Rgba32>();
            byte dr = (byte)Math.Clamp((int)(p.R * (1 - factor)), 0, 255);
            byte dg = (byte)Math.Clamp((int)(p.G * (1 - factor)), 0, 255);
            byte db = (byte)Math.Clamp((int)(p.B * (1 - factor)), 0, 255);
            return Color.FromRgb(dr, dg, db);
        }
    }
}
