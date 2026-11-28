using System.IO;
using FlappyBirdGame.Models;

namespace FlappyBirdGame.Services;

/// <summary>
/// İsteğe Bağlı Geliştirme: En yüksek skor bilgisini kalıcı olarak dosyada (highscore.txt)
/// saklayan ve okuyan sınıf.
/// </summary>
public class HighScoreStorage
{
    private readonly string _filePath;
    private readonly Dictionary<DifficultyLevel, int> _scores = new()
    {
        { DifficultyLevel.Kolay, 0 },
        { DifficultyLevel.Normal, 0 },
        { DifficultyLevel.Zor, 0 }
    };

    public string FilePath => _filePath;

    public HighScoreStorage(string fileName = "highscore.txt")
    {
        _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
        LoadFromFile();
    }

    /// <summary>
    /// Belirtilen zorluk seviyesi için kaydedilmiş en yüksek skoru döndürür.
    /// </summary>
    public int GetHighScore(DifficultyLevel difficulty)
    {
        return _scores.TryGetValue(difficulty, out int score) ? score : 0;
    }

    /// <summary>
    /// Tüm zorluk seviyeleri arasındaki en yüksek genel rekoru döndürür.
    /// </summary>
    public int GetOverallHighScore()
    {
        return _scores.Values.Max();
    }

    /// <summary>
    /// Yeni skor mevcut rekordan büyükse günceller ve dosyaya kaydeder.
    /// </summary>
    public void SaveIfHigher(DifficultyLevel difficulty, int newScore)
    {
        int current = GetHighScore(difficulty);
        if (newScore > current)
        {
            _scores[difficulty] = newScore;
            SaveToFile();
        }
    }

    /// <summary>
    /// Dosyadan skor verilerini okur. Dosya yoksa varsayılan olarak 0 kabul eder.
    /// </summary>
    public void LoadFromFile()
    {
        try
        {
            if (!File.Exists(_filePath))
                return;

            string[] lines = File.ReadAllLines(_filePath);
            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim();
                if (string.IsNullOrEmpty(line) || line.StartsWith('#'))
                    continue;

                // Tek satırlık düz sayı formatı desteği
                if (int.TryParse(line, out int singleValue))
                {
                    foreach (DifficultyLevel level in Enum.GetValues<DifficultyLevel>())
                    {
                        _scores[level] = Math.Max(_scores[level], singleValue);
                    }
                    continue;
                }

                // Anahtar=Değer formatı (Örn: Normal=15)
                string[] parts = line.Split('=', ':');
                if (parts.Length == 2 &&
                    Enum.TryParse(parts[0].Trim(), ignoreCase: true, out DifficultyLevel parsedLevel) &&
                    int.TryParse(parts[1].Trim(), out int scoreValue))
                {
                    _scores[parsedLevel] = Math.Max(0, scoreValue);
                }
            }
        }
        catch
        {
            // Dosya okuma hatası durumunda oyunu kesintiye uğratma
        }
    }

    /// <summary>
    /// En yüksek skorları highscore.txt dosyasına yazar.
    /// </summary>
    public void SaveToFile()
    {
        try
        {
            List<string> lines = new()
            {
                "# Flappy Bird En Yüksek Skor Kayıtları",
                $"Kolay={_scores[DifficultyLevel.Kolay]}",
                $"Normal={_scores[DifficultyLevel.Normal]}",
                $"Zor={_scores[DifficultyLevel.Zor]}"
            };
            File.WriteAllLines(_filePath, lines);
        }
        catch
        {
            // Dosya yazma izni hatası durumunda oyunu kesintiye uğratma
        }
    }
}

