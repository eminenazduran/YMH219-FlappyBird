namespace FlappyBirdGame.Models;

/// <summary>
/// Oyunun zorluk seviyelerini tanımlayan numaralandırma (Enum).
/// </summary>
public enum DifficultyLevel
{
    Kolay = 0,
    Normal = 1,
    Zor = 2
}

/// <summary>
/// Seçilen zorluk seviyesine göre oyunun fizik ve hız parametrelerini tutan sınıf.
/// </summary>
public class DifficultyConfig
{
    public DifficultyLevel Level { get; init; }
    public string DisplayName { get; init; } = string.Empty;
    public int InitialPipeSpeed { get; init; }
    public int MaxPipeSpeed { get; init; }
    public int PipeGapSize { get; init; }
    public double Gravity { get; init; }
    public double JumpStrength { get; init; }
    public int PointsPerLevel { get; init; }
    public int SpeedIncrementPerLevel { get; init; }

    /// <summary>
    /// Belirtilen zorluk seviyesi için yapılandırma nesnesini döndürür.
    /// </summary>
    public static DifficultyConfig Create(DifficultyLevel difficulty)
    {
        return difficulty switch
        {
            DifficultyLevel.Kolay => new DifficultyConfig
            {
                Level = DifficultyLevel.Kolay,
                DisplayName = "Kolay",
                InitialPipeSpeed = 5,
                MaxPipeSpeed = 10,
                PipeGapSize = 175,
                Gravity = 0.62,
                JumpStrength = -9.2,
                PointsPerLevel = 5,
                SpeedIncrementPerLevel = 1
            },
            DifficultyLevel.Zor => new DifficultyConfig
            {
                Level = DifficultyLevel.Zor,
                DisplayName = "Zor",
                InitialPipeSpeed = 8,
                MaxPipeSpeed = 15,
                PipeGapSize = 130,
                Gravity = 0.82,
                JumpStrength = -10.5,
                PointsPerLevel = 4,
                SpeedIncrementPerLevel = 1
            },
            _ => new DifficultyConfig
            {
                Level = DifficultyLevel.Normal,
                DisplayName = "Normal",
                InitialPipeSpeed = 6,
                MaxPipeSpeed = 12,
                PipeGapSize = 152,
                Gravity = 0.72,
                JumpStrength = -9.8,
                PointsPerLevel = 5,
                SpeedIncrementPerLevel = 1
            }
        };
    }
}

