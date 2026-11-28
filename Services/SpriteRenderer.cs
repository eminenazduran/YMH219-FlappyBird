using System.Drawing;
using System.Drawing.Drawing2D;

namespace FlappyBirdGame.Services;

/// <summary>
/// Harici resim dosyalarına bağımlı kalmadan çalışma zamanında (GDI+ ile)
/// kuş, boru (engel), zemin ve bulut görsellerini üreten yardımcı sınıf.
/// </summary>
public static class SpriteRenderer
{
    public static readonly Color SkyColor = Color.FromArgb(112, 197, 206);

    // Kuş animasyon kareleri önbelleği: [kanatKaresi: 0..2, eğimDurumu: 0..2 (yukarı, düz, aşağı)]
    private static Bitmap[,]? _birdSprites;

    /// <summary>
    /// Kuşun kanat çırpma ve dikey hız eğimine göre uygun görselini döndürür.
    /// </summary>
    public static Bitmap GetBirdSprite(int wingFrame, double velocityY, int width = 46, int height = 34)
    {
        if (_birdSprites == null)
        {
            InitializeBirdSprites(width, height);
        }

        int safeWing = Math.Clamp(wingFrame, 0, 2);
        int pitchIndex = velocityY < -2.0 ? 0 : (velocityY > 3.5 ? 2 : 1);
        return _birdSprites![safeWing, pitchIndex];
    }

    private static void InitializeBirdSprites(int width, int height)
    {
        _birdSprites = new Bitmap[3, 3];
        float[] angles = { -16f, 0f, 20f };

        for (int wing = 0; wing < 3; wing++)
        {
            for (int pitch = 0; pitch < 3; pitch++)
            {
                _birdSprites[wing, pitch] = CreateBirdBitmap(width, height, wing, angles[pitch]);
            }
        }
    }

    private static Bitmap CreateBirdBitmap(int width, int height, int wingState, float angle)
    {
        Bitmap bmp = new Bitmap(width, height);
        using Graphics g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(SkyColor);

        // Döndürme dönüşümü
        g.TranslateTransform(width / 2f, height / 2f);
        g.RotateTransform(angle);
        g.TranslateTransform(-width / 2f, -height / 2f);

        Rectangle bodyRect = new Rectangle(6, 5, width - 16, height - 10);

        // Gövde dolgusu (altın sarısı - turuncu gradyan)
        using (LinearGradientBrush bodyBrush = new LinearGradientBrush(
            bodyRect,
            Color.FromArgb(255, 235, 59),
            Color.FromArgb(245, 158, 11),
            LinearGradientMode.Vertical))
        {
            g.FillEllipse(bodyBrush, bodyRect);
        }

        // Karın altı açık renk vurgu
        using (SolidBrush bellyBrush = new SolidBrush(Color.FromArgb(140, 254, 249, 195)))
        {
            g.FillEllipse(bellyBrush, 10, height / 2, width - 24, (height / 2) - 6);
        }

        // Gövde dış çizgisi
        using (Pen outlinePen = new Pen(Color.FromArgb(65, 45, 15), 2.2f))
        {
            g.DrawEllipse(outlinePen, bodyRect);
        }

        // Kuyruk tüyleri
        Point[] tailPoints =
        {
            new Point(7, height / 2 - 3),
            new Point(1, height / 2 - 7),
            new Point(3, height / 2),
            new Point(1, height / 2 + 5),
            new Point(7, height / 2 + 3)
        };
        using (SolidBrush tailBrush = new SolidBrush(Color.FromArgb(234, 88, 12)))
        using (Pen tailPen = new Pen(Color.FromArgb(65, 45, 15), 1.8f))
        {
            g.FillPolygon(tailBrush, tailPoints);
            g.DrawPolygon(tailPen, tailPoints);
        }

        // Göz (beyaz kısım ve göz bebeği)
        Rectangle eyeRect = new Rectangle(width - 21, 7, 10, 10);
        g.FillEllipse(Brushes.White, eyeRect);
        using (Pen eyePen = new Pen(Color.FromArgb(65, 45, 15), 1.8f))
        {
            g.DrawEllipse(eyePen, eyeRect);
        }
        g.FillEllipse(Brushes.Black, width - 16, 10, 4, 5);
        g.FillEllipse(Brushes.White, width - 15, 10, 2, 2);

        // Gaga (üst ve alt)
        Point[] upperBeak =
        {
            new Point(width - 12, 14),
            new Point(width - 1, 17),
            new Point(width - 12, 20)
        };
        Point[] lowerBeak =
        {
            new Point(width - 12, 20),
            new Point(width - 3, 21),
            new Point(width - 12, 24)
        };
        using (SolidBrush beakBrush = new SolidBrush(Color.FromArgb(239, 68, 68)))
        using (SolidBrush lowerBeakBrush = new SolidBrush(Color.FromArgb(220, 38, 38)))
        using (Pen beakPen = new Pen(Color.FromArgb(65, 45, 15), 1.8f))
        {
            g.FillPolygon(beakBrush, upperBeak);
            g.DrawPolygon(beakPen, upperBeak);
            g.FillPolygon(lowerBeakBrush, lowerBeak);
            g.DrawPolygon(beakPen, lowerBeak);
        }

        // Kanat (wingState: 0 = yukarı, 1 = orta, 2 = aşağı)
        int wingY = wingState switch
        {
            0 => 9,
            1 => 14,
            _ => 18
        };
        Rectangle wingRect = new Rectangle(11, wingY, 14, 9);
        using (SolidBrush wingBrush = new SolidBrush(Color.FromArgb(254, 240, 138)))
        using (Pen wingPen = new Pen(Color.FromArgb(65, 45, 15), 1.8f))
        {
            g.FillEllipse(wingBrush, wingRect);
            g.DrawEllipse(wingPen, wingRect);
        }

        return bmp;
    }

    /// <summary>
    /// Üst veya alt engel (boru) için 3 boyutlu görünümlü Bitmap üretir.
    /// </summary>
    public static Bitmap CreatePipeBitmap(int width, int height, bool isTopPipe)
    {
        int safeWidth = Math.Max(width, 20);
        int safeHeight = Math.Max(height, 28);
        Bitmap bmp = new Bitmap(safeWidth, safeHeight);

        using Graphics g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.None;
        g.Clear(SkyColor);

        int capHeight = Math.Min(24, safeHeight - 2);
        int bodyMargin = 4;
        int bodyX = bodyMargin;
        int bodyWidth = safeWidth - (bodyMargin * 2);

        Rectangle bodyRect = isTopPipe
            ? new Rectangle(bodyX, 0, bodyWidth, Math.Max(1, safeHeight - capHeight))
            : new Rectangle(bodyX, capHeight, bodyWidth, Math.Max(1, safeHeight - capHeight));

        Rectangle capRect = isTopPipe
            ? new Rectangle(0, safeHeight - capHeight, safeWidth - 1, capHeight - 1)
            : new Rectangle(0, 0, safeWidth - 1, capHeight - 1);

        DrawPipeCylinder(g, bodyRect);
        DrawPipeCylinder(g, capRect);

        using Pen borderPen = new Pen(Color.FromArgb(28, 56, 20), 2f);
        g.DrawRectangle(borderPen, bodyRect.X, bodyRect.Y, bodyRect.Width - 1, bodyRect.Height);
        g.DrawRectangle(borderPen, capRect.X + 1, capRect.Y + 1, capRect.Width - 2, capRect.Height - 1);

        return bmp;
    }

    private static void DrawPipeCylinder(Graphics g, Rectangle rect)
    {
        if (rect.Width <= 0 || rect.Height <= 0)
            return;

        using LinearGradientBrush pipeBrush = new LinearGradientBrush(
            rect,
            Color.FromArgb(115, 191, 46),
            Color.FromArgb(62, 128, 22),
            LinearGradientMode.Horizontal);

        ColorBlend blend = new ColorBlend
        {
            Colors = new[]
            {
                Color.FromArgb(85, 148, 32),
                Color.FromArgb(164, 232, 92),
                Color.FromArgb(115, 191, 46),
                Color.FromArgb(64, 125, 22),
                Color.FromArgb(45, 92, 16)
            },
            Positions = new[] { 0.0f, 0.22f, 0.50f, 0.85f, 1.0f }
        };
        pipeBrush.InterpolationColors = blend;
        g.FillRectangle(pipeBrush, rect);

        // Parlak dikey yansıma şeridi
        int highlightX = rect.X + (int)(rect.Width * 0.18f);
        int highlightW = Math.Max(3, (int)(rect.Width * 0.08f));
        using SolidBrush highlightBrush = new SolidBrush(Color.FromArgb(95, 220, 255, 170));
        g.FillRectangle(highlightBrush, highlightX, rect.Y + 1, highlightW, Math.Max(1, rect.Height - 2));
    }

    /// <summary>
    /// Zemin kontrolü için çimen ve toprak dokulu görsel üretir.
    /// </summary>
    public static Bitmap CreateGroundBitmap(int width, int height)
    {
        int safeWidth = Math.Max(width, 100);
        int safeHeight = Math.Max(height, 40);
        Bitmap bmp = new Bitmap(safeWidth, safeHeight);

        using Graphics g = Graphics.FromImage(bmp);
        // Toprak tabanı
        using (SolidBrush dirtBrush = new SolidBrush(Color.FromArgb(222, 216, 149)))
        {
            g.FillRectangle(dirtBrush, 0, 0, safeWidth, safeHeight);
        }

        // Üst koyu sınır ve çimen kuşağı
        int grassHeight = 16;
        using (SolidBrush grassBrush = new SolidBrush(Color.FromArgb(115, 191, 46)))
        {
            g.FillRectangle(grassBrush, 0, 0, safeWidth, grassHeight);
        }

        // Çimen üzerindeki diyagonal şeritler (hareket hissini güçlendirir)
        using (SolidBrush stripeBrush = new SolidBrush(Color.FromArgb(88, 158, 30)))
        {
            for (int x = -20; x < safeWidth + 20; x += 24)
            {
                Point[] stripe =
                {
                    new Point(x, 3),
                    new Point(x + 12, 3),
                    new Point(x + 4, grassHeight - 2),
                    new Point(x - 8, grassHeight - 2)
                };
                g.FillPolygon(stripeBrush, stripe);
            }
        }

        // Üst ve alt çimen sınır çizgileri
        using (Pen darkBorder = new Pen(Color.FromArgb(45, 75, 20), 2f))
        {
            g.DrawLine(darkBorder, 0, 1, safeWidth, 1);
            g.DrawLine(darkBorder, 0, grassHeight, safeWidth, grassHeight);
        }

        // Toprak dokusu (küçük taş/kum detayları)
        using (SolidBrush pebbleBrush = new SolidBrush(Color.FromArgb(201, 192, 118)))
        {
            for (int x = 10; x < safeWidth - 10; x += 32)
            {
                g.FillRectangle(pebbleBrush, x, grassHeight + 10, 10, 4);
                g.FillRectangle(pebbleBrush, x + 16, grassHeight + 24, 8, 4);
            }
        }

        return bmp;
    }

    /// <summary>
    /// Arka plan bulut görseli üretir.
    /// </summary>
    public static Bitmap CreateCloudBitmap(int width, int height)
    {
        Bitmap bmp = new Bitmap(width, height);
        using Graphics g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(SkyColor);

        using SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(215, 242, 246));
        using SolidBrush cloudBrush = new SolidBrush(Color.FromArgb(248, 253, 255));

        // Alt gölge
        g.FillEllipse(shadowBrush, 6, height / 2 - 2, width - 12, height / 2);

        // Bulut kümeleri
        g.FillEllipse(cloudBrush, 6, height / 2 - 6, width / 3, height / 2);
        g.FillEllipse(cloudBrush, width / 4, 4, width / 2, height - 10);
        g.FillEllipse(cloudBrush, width / 2, height / 2 - 8, width / 2 - 6, height / 2 + 2);
        g.FillRectangle(cloudBrush, 16, height / 2, width - 32, height / 3);

        return bmp;
    }
}

