using System.IO;
using System.Media;

namespace FlappyBirdGame.Services;

/// <summary>
/// İsteğe Bağlı Geliştirme: Harici ses dosyasına ihtiyaç duymadan bellek içinde (WAV formatında)
/// zıplama, skor kazanma, seviye atlama ve çarpışma ses efektlerini üreten ve çalan sınıf.
/// </summary>
public class SoundManager : IDisposable
{
    private readonly SoundPlayer _jumpPlayer;
    private readonly SoundPlayer _scorePlayer;
    private readonly SoundPlayer _levelUpPlayer;
    private readonly SoundPlayer _gameOverPlayer;

    private readonly MemoryStream _jumpStream;
    private readonly MemoryStream _scoreStream;
    private readonly MemoryStream _levelUpStream;
    private readonly MemoryStream _gameOverStream;

    /// <summary>
    /// Ses efektlerinin aktif olup olmadığını belirler.
    /// </summary>
    public bool SoundEnabled { get; set; } = true;

    public SoundManager()
    {
        // 1. Zıplama (Kanat çırpma): kısa yükselen frekans
        _jumpStream = CreateFrequencySweepWav(startFreq: 320, endFreq: 580, durationMs: 65, volume: 0.22);
        _jumpPlayer = new SoundPlayer(_jumpStream);

        // 2. Skor kazanma: klasik iki notalı parlak ses
        _scoreStream = CreateMelodyWav(new[] { (987.77, 55), (1318.51, 110) }, volume: 0.25);
        _scorePlayer = new SoundPlayer(_scoreStream);

        // 3. Seviye atlama: üç notalı yükselen akor
        _levelUpStream = CreateMelodyWav(new[] { (523.25, 60), (659.25, 60), (783.99, 60), (1046.50, 130) }, volume: 0.25);
        _levelUpPlayer = new SoundPlayer(_levelUpStream);

        // 4. Oyun Bitti (Çarpışma): alçalan retro ses
        _gameOverStream = CreateMelodyWav(new[] { (392.00, 90), (311.13, 90), (246.94, 160) }, volume: 0.28);
        _gameOverPlayer = new SoundPlayer(_gameOverStream);
    }

    public void PlayJump() => PlaySafe(_jumpPlayer, _jumpStream);
    public void PlayScore() => PlaySafe(_scorePlayer, _scoreStream);
    public void PlayLevelUp() => PlaySafe(_levelUpPlayer, _levelUpStream);
    public void PlayGameOver() => PlaySafe(_gameOverPlayer, _gameOverStream);

    private void PlaySafe(SoundPlayer player, MemoryStream stream)
    {
        if (!SoundEnabled)
            return;

        try
        {
            stream.Position = 0;
            player.Play();
        }
        catch
        {
            // Ses cihazı yoksa veya meşgulse sessizce devam et
        }
    }

    private static MemoryStream CreateFrequencySweepWav(double startFreq, double endFreq, int durationMs, double volume)
    {
        const int sampleRate = 22050;
        int totalSamples = (sampleRate * durationMs) / 1000;
        short[] samples = new short[totalSamples];

        double phase = 0;
        for (int i = 0; i < totalSamples; i++)
        {
            double progress = (double)i / totalSamples;
            double freq = startFreq + (endFreq - startFreq) * progress;
            double envelope = Math.Sin(progress * Math.PI); // Yumuşak başlangıç ve bitiş
            phase += (2.0 * Math.PI * freq) / sampleRate;
            samples[i] = (short)(Math.Sin(phase) * short.MaxValue * volume * envelope);
        }

        return WritePcmWavStream(samples, sampleRate);
    }

    private static MemoryStream CreateMelodyWav((double Freq, int DurationMs)[] notes, double volume)
    {
        const int sampleRate = 22050;
        List<short> allSamples = new();

        foreach (var (freq, durationMs) in notes)
        {
            int noteSamples = (sampleRate * durationMs) / 1000;
            double phase = 0;
            for (int i = 0; i < noteSamples; i++)
            {
                double progress = (double)i / noteSamples;
                double envelope = progress < 0.1 ? progress / 0.1 : (1.0 - (progress * 0.6));
                phase += (2.0 * Math.PI * freq) / sampleRate;
                // Hafif üçgen/sinüs karışımı sıcak retro ton
                double wave = (Math.Sin(phase) * 0.8) + (Math.Sin(phase * 2) * 0.2);
                allSamples.Add((short)(wave * short.MaxValue * volume * envelope));
            }
        }

        return WritePcmWavStream(allSamples.ToArray(), sampleRate);
    }

    private static MemoryStream WritePcmWavStream(short[] samples, int sampleRate)
    {
        MemoryStream ms = new MemoryStream();
        BinaryWriter writer = new BinaryWriter(ms);

        int byteRate = sampleRate * 2;
        int dataSize = samples.Length * 2;

        // RIFF WAV Başlığı
        writer.Write("RIFF"u8.ToArray());
        writer.Write(36 + dataSize);
        writer.Write("WAVE"u8.ToArray());
        writer.Write("fmt "u8.ToArray());
        writer.Write(16);               // PCM chunk boyutu
        writer.Write((short)1);         // AudioFormat = 1 (PCM)
        writer.Write((short)1);         // Kanal sayısı = 1 (Mono)
        writer.Write(sampleRate);       // Örnekleme hızı
        writer.Write(byteRate);         // ByteRate
        writer.Write((short)2);         // BlockAlign
        writer.Write((short)16);        // BitsPerSample
        writer.Write("data"u8.ToArray());
        writer.Write(dataSize);

        foreach (short sample in samples)
        {
            writer.Write(sample);
        }

        writer.Flush();
        ms.Position = 0;
        return ms;
    }

    public void Dispose()
    {
        _jumpPlayer.Dispose();
        _scorePlayer.Dispose();
        _levelUpPlayer.Dispose();
        _gameOverPlayer.Dispose();
        _jumpStream.Dispose();
        _scoreStream.Dispose();
        _levelUpStream.Dispose();
        _gameOverStream.Dispose();
    }
}

