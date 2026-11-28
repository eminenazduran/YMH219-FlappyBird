using System.Drawing;
using System.Windows.Forms;
using FlappyBirdGame.Services;

namespace FlappyBirdGame.Models;

/// <summary>
/// Ekranda sağdan sola hareket eden bir engel çiftini (Üst Boru ve Alt Boru) temsil eden sınıf.
/// </summary>
public class PipeObstacle
{
    /// <summary>
    /// Üstteki engel kontrolü.
    /// </summary>
    public PictureBox TopPipe { get; }

    /// <summary>
    /// Alttaki engel kontrolü.
    /// </summary>
    public PictureBox BottomPipe { get; }

    /// <summary>
    /// Üst ve alt boru arasındaki geçiş boşluğu yüksekliği (piksel).
    /// </summary>
    public int GapSize { get; set; }

    /// <summary>
    /// Oyuncunun bu engeli başarıyla geçip geçmediğini belirten bayrak (skor tekrarı önleme).
    /// </summary>
    public bool IsPassed { get; private set; }

    /// <summary>
    /// Engelin sol kenar (X) koordinatı.
    /// </summary>
    public int Left => TopPipe.Left;

    /// <summary>
    /// Engelin sağ kenar koordinatı.
    /// </summary>
    public int Right => TopPipe.Right;

    /// <summary>
    /// Engelin genişliği.
    /// </summary>
    public int Width => TopPipe.Width;

    public PipeObstacle(PictureBox topPipe, PictureBox bottomPipe, int gapSize = 152)
    {
        TopPipe = topPipe;
        BottomPipe = bottomPipe;
        GapSize = gapSize;
        IsPassed = false;
    }

    /// <summary>
    /// Engeli belirtilen hız kadar sola kaydırır.
    /// </summary>
    public void MoveLeft(int speed)
    {
        TopPipe.Left -= speed;
        BottomPipe.Left -= speed;
    }

    /// <summary>
    /// Engelin ekranın sol tarafından tamamen çıkıp çıkmadığını kontrol eder.
    /// </summary>
    public bool IsOffScreen()
    {
        return TopPipe.Right < 0;
    }

    /// <summary>
    /// Engeli belirtilen yatay konuma taşır, rastgele yeni bir boşluk yüksekliği belirler
    /// ve geçiş durumunu sıfırlar.
    /// </summary>
    public void Reposition(int newLeftX, int groundTopY, Random random)
    {
        int minTopPipeHeight = 55;
        int minBottomPipeHeight = 65;
        int maxTopPipeHeight = Math.Max(minTopPipeHeight + 20, groundTopY - GapSize - minBottomPipeHeight);

        int topHeight = random.Next(minTopPipeHeight, maxTopPipeHeight + 1);
        int bottomTopY = topHeight + GapSize;
        int bottomHeight = Math.Max(minBottomPipeHeight, groundTopY - bottomTopY);

        TopPipe.Bounds = new Rectangle(newLeftX, 0, TopPipe.Width, topHeight);
        BottomPipe.Bounds = new Rectangle(newLeftX, bottomTopY, BottomPipe.Width, bottomHeight);

        UpdateSprites();
        IsPassed = false;
    }

    /// <summary>
    /// Boru boyutları değiştiğinde 3B boru görsellerini yeniden üretir.
    /// </summary>
    public void UpdateSprites()
    {
        Image? oldTop = TopPipe.Image;
        TopPipe.Image = SpriteRenderer.CreatePipeBitmap(TopPipe.Width, TopPipe.Height, isTopPipe: true);
        oldTop?.Dispose();

        Image? oldBottom = BottomPipe.Image;
        BottomPipe.Image = SpriteRenderer.CreatePipeBitmap(BottomPipe.Width, BottomPipe.Height, isTopPipe: false);
        oldBottom?.Dispose();
    }

    /// <summary>
    /// Oyuncunun (kuşun) üst veya alt engele çarpıp çarpmadığını kontrol eder.
    /// </summary>
    public bool CheckCollision(Rectangle playerHitbox)
    {
        // Boru gövdesi kapaktan 4 piksel içeride olduğu için adil çarpışma alanı
        Rectangle topBounds = Rectangle.Inflate(TopPipe.Bounds, -3, 0);
        Rectangle bottomBounds = Rectangle.Inflate(BottomPipe.Bounds, -3, 0);

        return playerHitbox.IntersectsWith(topBounds) || playerHitbox.IntersectsWith(bottomBounds);
    }

    /// <summary>
    /// Oyuncu bu engeli ilk kez geçtiyse IsPassed değerini true yapar ve true döndürür.
    /// </summary>
    public bool TryMarkAsPassed(int playerLeftX)
    {
        if (!IsPassed && Right < playerLeftX)
        {
            IsPassed = true;
            return true;
        }

        return false;
    }
}

