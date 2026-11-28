namespace FlappyBirdGame.Models;

/// <summary>
/// Oyunun hız, skor, seviye, zorluk ve temel durum bilgilerini (başladı, duraklatıldı, oyun bitti)
/// sınıf alanları ve özellikleri (Properties) ile düzenli şekilde yöneten sınıf.
/// </summary>
public class GameState
{
    /// <summary>
    /// Oyuncunun mevcut oyun içindeki anlık skoru.
    /// </summary>
    public int Score { get; private set; }

    /// <summary>
    /// Kaydedilmiş en yüksek skor.
    /// </summary>
    public int HighScore { get; private set; }

    /// <summary>
    /// Mevcut oyun seviyesi (skor arttıkça yükselir).
    /// </summary>
    public int Level { get; private set; } = 1;

    /// <summary>
    /// Engellerin sağdan sola anlık hareket hızı (piksel / tick).
    /// </summary>
    public int PipeSpeed { get; private set; }

    /// <summary>
    /// Oyunun aktif olarak devam edip etmediğini belirtir.
    /// </summary>
    public bool IsRunning { get; private set; }

    /// <summary>
    /// Oyunun çarpışma sonucu bitip bitmediğini belirtir.
    /// </summary>
    public bool IsGameOver { get; private set; }

    /// <summary>
    /// Oyunun geçici olarak duraklatılıp duraklatılmadığını belirtir.
    /// </summary>
    public bool IsPaused { get; private set; }

    /// <summary>
    /// Bu oyunda yeni bir rekor kırılıp kırılmadığını belirtir.
    /// </summary>
    public bool IsNewHighScore { get; private set; }

    /// <summary>
    /// Oyun bittiğinde ekranda gösterilecek çarpışma nedeni açıklaması.
    /// </summary>
    public string GameOverMessage { get; private set; } = string.Empty;

    /// <summary>
    /// Seçili zorluk seviyesi.
    /// </summary>
    public DifficultyLevel Difficulty { get; private set; } = DifficultyLevel.Normal;

    /// <summary>
    /// Seçili zorluk seviyesine ait fizik ve hız parametreleri.
    /// </summary>
    public DifficultyConfig Config { get; private set; }

    public GameState(int initialHighScore = 0)
    {
        HighScore = initialHighScore;
        Config = DifficultyConfig.Create(DifficultyLevel.Normal);
        PipeSpeed = Config.InitialPipeSpeed;
    }

    /// <summary>
    /// Yeni bir oyun başlatmak için tüm sayaçları ve durum özelliklerini sıfırlar.
    /// </summary>
    public void StartNewGame(DifficultyLevel difficulty, int savedHighScore)
    {
        Difficulty = difficulty;
        Config = DifficultyConfig.Create(difficulty);
        HighScore = Math.Max(HighScore, savedHighScore);

        Score = 0;
        Level = 1;
        PipeSpeed = Config.InitialPipeSpeed;
        IsRunning = true;
        IsGameOver = false;
        IsPaused = false;
        IsNewHighScore = false;
        GameOverMessage = string.Empty;
    }

    /// <summary>
    /// Bir engel başarıyla geçildiğinde skoru 1 artırır ve seviye/hız artışını hesaplar.
    /// </summary>
    /// <param name="leveledUp">Bu skor artışıyla birlikte yeni seviyeye geçildiyse true döner.</param>
    public void IncrementScore(out bool leveledUp)
    {
        leveledUp = false;
        if (!IsRunning || IsGameOver || IsPaused)
            return;

        Score++;

        if (Score > HighScore)
        {
            HighScore = Score;
            IsNewHighScore = true;
        }

        // Belirli sayıda engel geçildikçe seviyeyi ve oyun hızını artır
        int calculatedLevel = 1 + (Score / Config.PointsPerLevel);
        if (calculatedLevel > Level)
        {
            Level = calculatedLevel;
            int targetSpeed = Config.InitialPipeSpeed + ((Level - 1) * Config.SpeedIncrementPerLevel);
            PipeSpeed = Math.Min(targetSpeed, Config.MaxPipeSpeed);
            leveledUp = true;
        }
    }

    /// <summary>
    /// Oyuncu engele veya zemine çarptığında oyunu sonlandırır.
    /// </summary>
    public void EndGame(string reason)
    {
        IsRunning = false;
        IsGameOver = true;
        IsPaused = false;
        GameOverMessage = reason;
    }

    /// <summary>
    /// Oyunu duraklatır veya devam ettirir.
    /// </summary>
    public bool TogglePause()
    {
        if (!IsRunning || IsGameOver)
            return false;

        IsPaused = !IsPaused;
        return true;
    }

    /// <summary>
    /// Zorluk değiştiğinde en yüksek skoru günceller.
    /// </summary>
    public void SetHighScore(int highScore)
    {
        HighScore = Math.Max(0, highScore);
    }
}

