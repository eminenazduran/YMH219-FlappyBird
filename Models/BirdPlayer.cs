using System.Drawing;
using System.Windows.Forms;

namespace FlappyBirdGame.Models;

/// <summary>
/// Oyuncu (Kuş) nesnesini, hareket fiziğini (yer çekimi, zıplama hızı) ve
/// görsel bileşenini (PictureBox) yöneten sınıf.
/// </summary>
public class BirdPlayer
{
    /// <summary>
    /// Form üzerindeki kuş görsel kontrolü.
    /// </summary>
    public PictureBox Control { get; }

    /// <summary>
    /// Oyun başladığında kuşun konumlanacağı başlangıç noktası.
    /// </summary>
    public Point StartPosition { get; set; }

    /// <summary>
    /// Kuşun anlık dikey hızı (negatif değerler yukarı, pozitif değerler aşağı hareketi ifade eder).
    /// </summary>
    public double VelocityY { get; private set; }

    /// <summary>
    /// Her zamanlayıcı adımında dikey hıza eklenen yer çekimi ivmesi.
    /// </summary>
    public double Gravity { get; private set; }

    /// <summary>
    /// Zıplama tuşuna basıldığında uygulanacak dikey hız (yukarı yönlü).
    /// </summary>
    public double JumpStrength { get; private set; }

    /// <summary>
    /// Maksimum düşüş hızı sınırı.
    /// </summary>
    public double MaxFallSpeed { get; set; } = 12.0;

    /// <summary>
    /// Hassas dikey konum (ondalıklı yer çekimi hesaplamalarının kaybolmaması için).
    /// </summary>
    public double ExactY { get; private set; }

    /// <summary>
    /// Zıplama tuşunun basılı tutulup tutulmadığını takip eder (KeyDown / KeyUp kontrolü).
    /// </summary>
    public bool IsJumpKeyHeld { get; set; }

    /// <summary>
    /// Kanat çırpma animasyonu için kullanılan sayaç.
    /// </summary>
    public int WingFrame { get; private set; }

    private int _animationTickCounter;

    /// <summary>
    /// Hassas ve adil çarpışma kontrolü için kuşun iç sınırlarını döndüren özellik.
    /// </summary>
    public Rectangle Hitbox
    {
        get
        {
            Rectangle bounds = Control.Bounds;
            // Görsel kenar boşluklarını daraltarak adil bir çarpışma kutusu oluşturur
            return Rectangle.Inflate(bounds, -5, -4);
        }
    }

    public BirdPlayer(PictureBox birdControl, Point startPosition)
    {
        Control = birdControl;
        StartPosition = startPosition;
        ExactY = startPosition.Y;
        Gravity = 0.72;
        JumpStrength = -9.8;
    }

    /// <summary>
    /// Klavye veya fare ile zıplama eylemini gerçekleştirir.
    /// </summary>
    public void Jump()
    {
        VelocityY = JumpStrength;
        WingFrame = 0; // Kanat yukarı pozisyonu
    }

    /// <summary>
    /// Her Timer adımında yer çekimi etkisini uygular ve kuşun konumunu günceller.
    /// </summary>
    /// <param name="minTopLimit">Kuşun çıkabileceği en üst sınır (ekran tavanı).</param>
    public void UpdatePhysics(int minTopLimit = 0)
    {
        VelocityY += Gravity;
        if (VelocityY > MaxFallSpeed)
        {
            VelocityY = MaxFallSpeed;
        }

        ExactY += VelocityY;

        // Ekranın üst sınırından dışarı çıkmasını engelle
        if (ExactY < minTopLimit)
        {
            ExactY = minTopLimit;
            VelocityY = 0;
        }

        Control.Top = (int)Math.Round(ExactY);

        // Kanat çırpma animasyon sayacını güncelle
        _animationTickCounter++;
        if (_animationTickCounter >= 4)
        {
            _animationTickCounter = 0;
            WingFrame = (WingFrame + 1) % 3;
        }
    }

    /// <summary>
    /// Kuşun zemine çarpıp çarpmadığını kontrol eder.
    /// </summary>
    public bool CheckGroundCollision(Control groundControl)
    {
        return Hitbox.IntersectsWith(groundControl.Bounds) || Control.Bottom >= groundControl.Top;
    }

    /// <summary>
    /// Yeni oyun başlatıldığında kuşun konumunu ve fizik değerlerini sıfırlar.
    /// </summary>
    public void Reset(DifficultyConfig config)
    {
        Gravity = config.Gravity;
        JumpStrength = config.JumpStrength;
        VelocityY = 0;
        IsJumpKeyHeld = false;
        WingFrame = 1;
        _animationTickCounter = 0;
        ExactY = StartPosition.Y;
        Control.Location = StartPosition;
    }
}

