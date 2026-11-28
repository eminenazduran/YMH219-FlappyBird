using System.Drawing;
using System.Windows.Forms;
using FlappyBirdGame.Models;
using FlappyBirdGame.Services;

namespace FlappyBirdGame;

/// <summary>
/// Flappy Bird benzeri masaüstü oyununun ana pencere (Form) sınıfı.
/// Görsel bileşenlerin hareketi, zamanlayıcı döngüsü, klavye olayları ve çarpışma kontrollerini yönetir.
/// </summary>
public partial class Form1 : Form
{
    private const int FirstPipeStartX = 430;
    private const int PipeHorizontalSpacing = 290;

    private readonly BirdPlayer _bird;
    private readonly List<PipeObstacle> _obstacles;
    private readonly List<PictureBox> _clouds;
    private readonly GameState _gameState;
    private readonly HighScoreStorage _highScoreStorage;
    private readonly SoundManager _soundManager;
    private readonly Random _random = new();

    private int _bannerTicksRemaining;
    private int _cloudTickCounter;

    public Form1()
    {
        InitializeComponent();

        // Kalıcı yüksek skor ve ses yöneticilerini başlat
        _highScoreStorage = new HighScoreStorage();
        _soundManager = new SoundManager();

        // Oyun durumu ve oyuncu (kuş) nesnelerini oluştur
        int initialHighScore = _highScoreStorage.GetHighScore(DifficultyLevel.Normal);
        _gameState = new GameState(initialHighScore);
        _bird = new BirdPlayer(pbBird, new Point(140, 215));

        // En az 2 engel gereksinimini karşılamak üzere 3 adet engel çifti (Üst + Alt Boru) oluştur
        _obstacles = new List<PipeObstacle>
        {
            new PipeObstacle(pbPipeTop1, pbPipeBottom1),
            new PipeObstacle(pbPipeTop2, pbPipeBottom2),
            new PipeObstacle(pbPipeTop3, pbPipeBottom3)
        };

        _clouds = new List<PictureBox> { pbCloud1, pbCloud2, pbCloud3 };
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        // Görsel bileşenlerin çalışma zamanı grafiklerini üret
        pbBird.Image = SpriteRenderer.GetBirdSprite(1, 0);
        pbGround.Image = SpriteRenderer.CreateGroundBitmap(pbGround.Width, pbGround.Height);

        foreach (PictureBox cloud in _clouds)
        {
            cloud.Image = SpriteRenderer.CreateCloudBitmap(cloud.Width, cloud.Height);
        }

        // Varsayılan zorluk seviyesini "Normal" olarak seç
        cmbDifficulty.SelectedIndex = (int)DifficultyLevel.Normal;

        // Engelleri başlangıç konumlarına yerleştir
        ResetObstaclesForNewGame();

        // Başlangıç bilgi ekranını göster
        ShowWelcomeOverlay();
        UpdateHudLabels();
        ActiveControl = null;
    }

    /// <summary>
    /// Yeni oyun başlatır veya mevcut oyunu sıfırlayarak yeniden başlatır.
    /// </summary>
    private void StartOrRestartGame()
    {
        DifficultyLevel selectedDifficulty = GetSelectedDifficulty();
        int savedHighScore = _highScoreStorage.GetHighScore(selectedDifficulty);

        // Oyun durumu ve kuş nesnesini sıfırla
        _gameState.StartNewGame(selectedDifficulty, savedHighScore);
        _bird.Reset(_gameState.Config);
        pbBird.Image = SpriteRenderer.GetBirdSprite(_bird.WingFrame, _bird.VelocityY);

        // Engelleri ekranın sağ tarafına yeniden konumlandır
        ResetObstaclesForNewGame();

        // Arayüz panellerini güncelle
        pnlOverlay.Visible = false;
        lblStatusBanner.Visible = false;
        _bannerTicksRemaining = 0;

        // Oyun sırasında odak (focus) alt kontrollerde kalmasın ki Space ve Yön tuşları kuşu kontrol etsin
        cmbDifficulty.Enabled = false;
        ActiveControl = null;

        UpdateHudLabels();
        gameTimer.Start();

        // İlk zıplama hareketiyle başla
        _bird.Jump();
        _soundManager.PlayJump();
    }

    /// <summary>
    /// Tüm engel çiftlerini eşit aralıklarla başlangıç konumlarına yerleştirir.
    /// </summary>
    private void ResetObstaclesForNewGame()
    {
        for (int i = 0; i < _obstacles.Count; i++)
        {
            PipeObstacle obstacle = _obstacles[i];
            obstacle.GapSize = _gameState.Config.PipeGapSize;
            int startX = FirstPipeStartX + (i * PipeHorizontalSpacing);
            obstacle.Reposition(startX, pbGround.Top, _random);
        }
    }

    /// <summary>
    /// Timer kontrolünün her adımında (Tick) çalışan ana oyun döngüsü.
    /// </summary>
    private void gameTimer_Tick(object? sender, EventArgs e)
    {
        if (!_gameState.IsRunning || _gameState.IsGameOver || _gameState.IsPaused)
            return;

        // 1. Kuşun yer çekimi etkisiyle hareketini ve kanat animasyonunu güncelle
        _bird.UpdatePhysics(minTopLimit: 0);
        pbBird.Image = SpriteRenderer.GetBirdSprite(_bird.WingFrame, _bird.VelocityY);

        // 2. Zemin ve bulutların sola doğru kayma hareketini güncelle
        ScrollGroundAndClouds();

        // 3. Engelleri sağdan sola hareket ettir, skor ve ekran dışı kontrolü yap
        foreach (PipeObstacle obstacle in _obstacles)
        {
            obstacle.MoveLeft(_gameState.PipeSpeed);

            // Kuş engeli başarıyla geçti mi?
            if (obstacle.TryMarkAsPassed(_bird.Control.Left))
            {
                _gameState.IncrementScore(out bool leveledUp);
                _highScoreStorage.SaveIfHigher(_gameState.Difficulty, _gameState.Score);
                UpdateHudLabels();

                if (leveledUp)
                {
                    _soundManager.PlayLevelUp();
                    ShowTemporaryBanner(
                        $"SEVİYE {_gameState.Level}! HIZ ARTTI ({_gameState.PipeSpeed})",
                        Color.FromArgb(234, 88, 12),
                        durationTicks: 85);
                }
                else
                {
                    _soundManager.PlayScore();
                }
            }

            // Ekranın solundan çıkan engeli en sağdaki engelin arkasına yeniden konumlandır
            if (obstacle.IsOffScreen())
            {
                int rightmostX = _obstacles.Max(o => o.Left);
                int newX = Math.Max(ClientSize.Width + 20, rightmostX + PipeHorizontalSpacing);
                obstacle.GapSize = _gameState.Config.PipeGapSize;
                obstacle.Reposition(newX, pbGround.Top, _random);
            }
        }

        // 4. Çarpışma Kontrolleri (Zemin ve Engeller)
        if (_bird.CheckGroundCollision(pbGround))
        {
            TriggerGameOver("Zemine çarptınız! Oyun sona erdi.");
            return;
        }

        Rectangle birdHitbox = _bird.Hitbox;
        foreach (PipeObstacle obstacle in _obstacles)
        {
            if (obstacle.CheckCollision(birdHitbox))
            {
                TriggerGameOver("Engele çarptınız! Oyun sona erdi.");
                return;
            }
        }

        // 5. Bildirim başlığı süresini güncelle
        if (_bannerTicksRemaining > 0)
        {
            _bannerTicksRemaining--;
            if (_bannerTicksRemaining == 0 && !_gameState.IsPaused)
            {
                lblStatusBanner.Visible = false;
            }
        }
    }

    /// <summary>
    /// Zemini ve arka plan bulutlarını sola kaydırarak akıcı hareket hissi oluşturur.
    /// </summary>
    private void ScrollGroundAndClouds()
    {
        pbGround.Left -= _gameState.PipeSpeed;
        if (pbGround.Left <= -24)
        {
            pbGround.Left = 0;
        }

        _cloudTickCounter++;
        if (_cloudTickCounter >= 2)
        {
            _cloudTickCounter = 0;
            foreach (PictureBox cloud in _clouds)
            {
                cloud.Left -= 1;
                if (cloud.Right < 0)
                {
                    cloud.Left = ClientSize.Width + _random.Next(20, 90);
                    cloud.Top = _random.Next(45, 140);
                }
            }
        }
    }

    /// <summary>
    /// Çarpışma gerçekleştiğinde oyunu durdurur, rekoru kaydeder ve Game Over panelini gösterir.
    /// </summary>
    private void TriggerGameOver(string reason)
    {
        gameTimer.Stop();
        _gameState.EndGame(reason);
        _highScoreStorage.SaveIfHigher(_gameState.Difficulty, _gameState.Score);
        _soundManager.PlayGameOver();

        cmbDifficulty.Enabled = true;
        lblStatusBanner.Visible = false;
        _bannerTicksRemaining = 0;
        UpdateHudLabels();

        // Game Over panelini doldur ve göster
        lblOverlayTitle.Text = "GAME OVER";
        lblOverlayTitle.ForeColor = Color.FromArgb(248, 113, 113);
        lblOverlayReason.Text = reason;

        lblOverlayScore.Text = _gameState.IsNewHighScore
            ? $"Skorunuz: {_gameState.Score}  (YENİ REKOR!)"
            : $"Skorunuz: {_gameState.Score}";

        lblOverlayHighScore.Text = $"En Yüksek Skor ({_gameState.Config.DisplayName}): {_gameState.HighScore}";
        lblOverlayLevel.Text = $"Ulaşılan Seviye: {_gameState.Level}  |  Zorluk: {_gameState.Config.DisplayName}";
        btnRestartGame.Text = "YENİDEN BAŞLAT (SPACE / ENTER)";

        pnlOverlay.BringToFront();
        pnlOverlay.Visible = true;
        ActiveControl = null;
    }

    /// <summary>
    /// Oyun ilk açıldığında karşılama ekranını gösterir.
    /// </summary>
    private void ShowWelcomeOverlay()
    {
        DifficultyLevel difficulty = GetSelectedDifficulty();
        int highScore = _highScoreStorage.GetHighScore(difficulty);
        _gameState.SetHighScore(highScore);

        lblOverlayTitle.Text = "FLAPPY BIRD";
        lblOverlayTitle.ForeColor = Color.FromArgb(250, 204, 21);
        lblOverlayReason.Text = "SPACE, Yukarı Ok (↑), W veya Sol Tık ile zıplayarak\nengellerin arasından geçin!";
        lblOverlayScore.Text = "Hazır mısınız?";
        lblOverlayHighScore.Text = $"En Yüksek Skor ({difficulty}): {highScore}";
        lblOverlayLevel.Text = $"Başlangıç Seviyesi: 1  |  Zorluk: {difficulty}";
        btnRestartGame.Text = "OYUNA BAŞLA (SPACE / ENTER)";

        pnlOverlay.BringToFront();
        pnlOverlay.Visible = true;
    }

    /// <summary>
    /// Üst kısımdaki Skor, Rekor, Seviye ve Hız etiketlerini günceller.
    /// </summary>
    private void UpdateHudLabels()
    {
        lblScore.Text = $"SKOR: {_gameState.Score}";
        lblHighScore.Text = $"REKOR: {_gameState.HighScore}";
        lblLevel.Text = $"SEVİYE: {_gameState.Level}";
        lblSpeed.Text = $"HIZ: {_gameState.PipeSpeed}";
    }

    /// <summary>
    /// Seviye atlama veya duraklatma durumunda üstte bilgi bandı gösterir.
    /// </summary>
    private void ShowTemporaryBanner(string text, Color backColor, int durationTicks)
    {
        lblStatusBanner.Text = text;
        lblStatusBanner.BackColor = backColor;
        lblStatusBanner.Visible = true;
        _bannerTicksRemaining = durationTicks;
    }

    /// <summary>
    /// Oyunu duraklatır veya kaldığı yerden devam ettirir.
    /// </summary>
    private void TogglePauseGame()
    {
        if (!_gameState.TogglePause())
            return;

        if (_gameState.IsPaused)
        {
            gameTimer.Stop();
            cmbDifficulty.Enabled = true;
            lblStatusBanner.Text = "DURAKLATILDI (Devam: P)";
            lblStatusBanner.BackColor = Color.FromArgb(37, 99, 235);
            lblStatusBanner.Visible = true;
        }
        else
        {
            cmbDifficulty.Enabled = false;
            lblStatusBanner.Visible = false;
            ActiveControl = null;
            gameTimer.Start();
        }
    }

    private DifficultyLevel GetSelectedDifficulty()
    {
        if (cmbDifficulty.SelectedIndex >= 0 && cmbDifficulty.SelectedIndex <= 2)
        {
            return (DifficultyLevel)cmbDifficulty.SelectedIndex;
        }
        return DifficultyLevel.Normal;
    }

    // =========================================================================
    // KLAVYE VE FARE OLAYLARI (KeyDown, KeyUp, PreviewKeyDown, MouseDown)
    // =========================================================================

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        // Alt kontrollerden biri odaklanmışsa (Button/CheckBox), oyun tuşlarının
        // buton tetiklemesini önleyip doğrudan Form1_KeyDown olayına düşmesini sağlar.
        if (keyData is Keys.Space or Keys.Up or Keys.Down or Keys.W or Keys.P or Keys.R)
        {
            if (ActiveControl != null)
            {
                ActiveControl = null;
            }
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void Form1_PreviewKeyDown(object? sender, PreviewKeyDownEventArgs e)
    {
        // Yön tuşlarının ve Boşluk tuşunun her zaman Form tarafından yakalanmasını sağlar
        if (e.KeyCode is Keys.Up or Keys.Down or Keys.Left or Keys.Right or Keys.Space or Keys.Enter)
        {
            e.IsInputKey = true;
        }
    }

    private void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        // Zıplama tuşları: Space, Yukarı Ok veya W
        if (e.KeyCode is Keys.Space or Keys.Up or Keys.W)
        {
            // Oyun henüz başlamadıysa veya bittiyse yeni oyun başlat
            if (!_gameState.IsRunning || _gameState.IsGameOver)
            {
                StartOrRestartGame();
                e.Handled = true;
                return;
            }

            // Oyun devam ediyorsa ve tuş basılı tutulmuyorsa zıpla
            if (!_gameState.IsPaused && !_bird.IsJumpKeyHeld)
            {
                _bird.IsJumpKeyHeld = true;
                _bird.Jump();
                _soundManager.PlayJump();
            }

            e.Handled = true;
        }
        else if (e.KeyCode == Keys.P)
        {
            TogglePauseGame();
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.R)
        {
            StartOrRestartGame();
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.Enter && (!_gameState.IsRunning || _gameState.IsGameOver))
        {
            StartOrRestartGame();
            e.Handled = true;
        }
    }

    private void Form1_KeyUp(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Space or Keys.Up or Keys.W)
        {
            _bird.IsJumpKeyHeld = false;
        }
    }

    private void GameArea_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left)
            return;

        if (!_gameState.IsRunning || _gameState.IsGameOver)
        {
            StartOrRestartGame();
            return;
        }

        if (!_gameState.IsPaused)
        {
            _bird.Jump();
            _soundManager.PlayJump();
        }
    }

    private void btnRestartGame_Click(object? sender, EventArgs e)
    {
        StartOrRestartGame();
    }

    private void cmbDifficulty_SelectedIndexChanged(object? sender, EventArgs e)
    {
        DifficultyLevel selected = GetSelectedDifficulty();
        int savedHigh = _highScoreStorage.GetHighScore(selected);
        _gameState.SetHighScore(savedHigh);

        if (!_gameState.IsRunning)
        {
            DifficultyConfig cfg = DifficultyConfig.Create(selected);
            lblSpeed.Text = $"HIZ: {cfg.InitialPipeSpeed}";
            lblHighScore.Text = $"REKOR: {savedHigh}";
            lblOverlayHighScore.Text = $"En Yüksek Skor ({cfg.DisplayName}): {savedHigh}";
            lblOverlayLevel.Text = $"Seviye: {_gameState.Level}  |  Zorluk: {cfg.DisplayName}";
        }

        ActiveControl = null;
    }

    private void chkSound_CheckedChanged(object? sender, EventArgs e)
    {
        _soundManager.SoundEnabled = chkSound.Checked;
        ActiveControl = null;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        gameTimer.Stop();
        _soundManager.Dispose();
        base.OnFormClosed(e);
    }
}
