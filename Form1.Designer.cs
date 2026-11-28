namespace FlappyBirdGame;

partial class Form1
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null!;

    // Zamanlayıcı (Oyun döngüsü)
    private System.Windows.Forms.Timer gameTimer = null!;

    // Görsel Oyun Bileşenleri (Kuş, Engeller, Zemin, Bulutlar)
    private System.Windows.Forms.PictureBox pbBird = null!;
    private System.Windows.Forms.PictureBox pbPipeTop1 = null!;
    private System.Windows.Forms.PictureBox pbPipeBottom1 = null!;
    private System.Windows.Forms.PictureBox pbPipeTop2 = null!;
    private System.Windows.Forms.PictureBox pbPipeBottom2 = null!;
    private System.Windows.Forms.PictureBox pbPipeTop3 = null!;
    private System.Windows.Forms.PictureBox pbPipeBottom3 = null!;
    private System.Windows.Forms.PictureBox pbGround = null!;
    private System.Windows.Forms.PictureBox pbCloud1 = null!;
    private System.Windows.Forms.PictureBox pbCloud2 = null!;
    private System.Windows.Forms.PictureBox pbCloud3 = null!;

    // Üst Bilgi Göstergeleri (Skor, En Yüksek Skor, Seviye, Hız)
    private System.Windows.Forms.Label lblScore = null!;
    private System.Windows.Forms.Label lblHighScore = null!;
    private System.Windows.Forms.Label lblLevel = null!;
    private System.Windows.Forms.Label lblSpeed = null!;
    private System.Windows.Forms.Label lblStatusBanner = null!;

    // Alt Kontrol Çubuğu
    private System.Windows.Forms.Panel pnlBottomBar = null!;
    private System.Windows.Forms.Label lblControlsInfo = null!;
    private System.Windows.Forms.Label lblDifficulty = null!;
    private System.Windows.Forms.ComboBox cmbDifficulty = null!;
    private System.Windows.Forms.CheckBox chkSound = null!;
    private System.Windows.Forms.Button btnTopRestart = null!;

    // Game Over / Başlangıç Bilgi Paneli
    private System.Windows.Forms.Panel pnlOverlay = null!;
    private System.Windows.Forms.Label lblOverlayTitle = null!;
    private System.Windows.Forms.Label lblOverlayReason = null!;
    private System.Windows.Forms.Panel pnlOverlayStats = null!;
    private System.Windows.Forms.Label lblOverlayScore = null!;
    private System.Windows.Forms.Label lblOverlayHighScore = null!;
    private System.Windows.Forms.Label lblOverlayLevel = null!;
    private System.Windows.Forms.Button btnRestartGame = null!;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        gameTimer = new System.Windows.Forms.Timer(components);
        pbBird = new System.Windows.Forms.PictureBox();
        pbPipeTop1 = new System.Windows.Forms.PictureBox();
        pbPipeBottom1 = new System.Windows.Forms.PictureBox();
        pbPipeTop2 = new System.Windows.Forms.PictureBox();
        pbPipeBottom2 = new System.Windows.Forms.PictureBox();
        pbPipeTop3 = new System.Windows.Forms.PictureBox();
        pbPipeBottom3 = new System.Windows.Forms.PictureBox();
        pbGround = new System.Windows.Forms.PictureBox();
        pbCloud1 = new System.Windows.Forms.PictureBox();
        pbCloud2 = new System.Windows.Forms.PictureBox();
        pbCloud3 = new System.Windows.Forms.PictureBox();
        lblScore = new System.Windows.Forms.Label();
        lblHighScore = new System.Windows.Forms.Label();
        lblLevel = new System.Windows.Forms.Label();
        lblSpeed = new System.Windows.Forms.Label();
        lblStatusBanner = new System.Windows.Forms.Label();
        pnlBottomBar = new System.Windows.Forms.Panel();
        lblControlsInfo = new System.Windows.Forms.Label();
        lblDifficulty = new System.Windows.Forms.Label();
        cmbDifficulty = new System.Windows.Forms.ComboBox();
        chkSound = new System.Windows.Forms.CheckBox();
        btnTopRestart = new System.Windows.Forms.Button();
        pnlOverlay = new System.Windows.Forms.Panel();
        lblOverlayTitle = new System.Windows.Forms.Label();
        lblOverlayReason = new System.Windows.Forms.Label();
        pnlOverlayStats = new System.Windows.Forms.Panel();
        lblOverlayScore = new System.Windows.Forms.Label();
        lblOverlayHighScore = new System.Windows.Forms.Label();
        lblOverlayLevel = new System.Windows.Forms.Label();
        btnRestartGame = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)pbBird).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pbPipeTop1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pbPipeBottom1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pbPipeTop2).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pbPipeBottom2).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pbPipeTop3).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pbPipeBottom3).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pbGround).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pbCloud1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pbCloud2).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pbCloud3).BeginInit();
        pnlBottomBar.SuspendLayout();
        pnlOverlay.SuspendLayout();
        pnlOverlayStats.SuspendLayout();
        SuspendLayout();
        // 
        // gameTimer
        // 
        gameTimer.Interval = 18;
        gameTimer.Tick += gameTimer_Tick;
        // 
        // pbBird
        // 
        pbBird.BackColor = System.Drawing.Color.FromArgb(112, 197, 206);
        pbBird.Location = new System.Drawing.Point(140, 215);
        pbBird.Name = "pbBird";
        pbBird.Size = new System.Drawing.Size(46, 34);
        pbBird.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        pbBird.TabIndex = 0;
        pbBird.TabStop = false;
        pbBird.MouseDown += GameArea_MouseDown;
        // 
        // pbPipeTop1
        // 
        pbPipeTop1.BackColor = System.Drawing.Color.FromArgb(115, 191, 46);
        pbPipeTop1.Location = new System.Drawing.Point(450, 0);
        pbPipeTop1.Name = "pbPipeTop1";
        pbPipeTop1.Size = new System.Drawing.Size(66, 150);
        pbPipeTop1.TabIndex = 1;
        pbPipeTop1.TabStop = false;
        pbPipeTop1.MouseDown += GameArea_MouseDown;
        // 
        // pbPipeBottom1
        // 
        pbPipeBottom1.BackColor = System.Drawing.Color.FromArgb(115, 191, 46);
        pbPipeBottom1.Location = new System.Drawing.Point(450, 302);
        pbPipeBottom1.Name = "pbPipeBottom1";
        pbPipeBottom1.Size = new System.Drawing.Size(66, 168);
        pbPipeBottom1.TabIndex = 2;
        pbPipeBottom1.TabStop = false;
        pbPipeBottom1.MouseDown += GameArea_MouseDown;
        // 
        // pbPipeTop2
        // 
        pbPipeTop2.BackColor = System.Drawing.Color.FromArgb(115, 191, 46);
        pbPipeTop2.Location = new System.Drawing.Point(740, 0);
        pbPipeTop2.Name = "pbPipeTop2";
        pbPipeTop2.Size = new System.Drawing.Size(66, 190);
        pbPipeTop2.TabIndex = 3;
        pbPipeTop2.TabStop = false;
        pbPipeTop2.MouseDown += GameArea_MouseDown;
        // 
        // pbPipeBottom2
        // 
        pbPipeBottom2.BackColor = System.Drawing.Color.FromArgb(115, 191, 46);
        pbPipeBottom2.Location = new System.Drawing.Point(740, 342);
        pbPipeBottom2.Name = "pbPipeBottom2";
        pbPipeBottom2.Size = new System.Drawing.Size(66, 128);
        pbPipeBottom2.TabIndex = 4;
        pbPipeBottom2.TabStop = false;
        pbPipeBottom2.MouseDown += GameArea_MouseDown;
        // 
        // pbPipeTop3
        // 
        pbPipeTop3.BackColor = System.Drawing.Color.FromArgb(115, 191, 46);
        pbPipeTop3.Location = new System.Drawing.Point(1030, 0);
        pbPipeTop3.Name = "pbPipeTop3";
        pbPipeTop3.Size = new System.Drawing.Size(66, 110);
        pbPipeTop3.TabIndex = 5;
        pbPipeTop3.TabStop = false;
        pbPipeTop3.MouseDown += GameArea_MouseDown;
        // 
        // pbPipeBottom3
        // 
        pbPipeBottom3.BackColor = System.Drawing.Color.FromArgb(115, 191, 46);
        pbPipeBottom3.Location = new System.Drawing.Point(1030, 262);
        pbPipeBottom3.Name = "pbPipeBottom3";
        pbPipeBottom3.Size = new System.Drawing.Size(66, 208);
        pbPipeBottom3.TabIndex = 6;
        pbPipeBottom3.TabStop = false;
        pbPipeBottom3.MouseDown += GameArea_MouseDown;
        // 
        // pbGround
        // 
        pbGround.BackColor = System.Drawing.Color.FromArgb(222, 216, 149);
        pbGround.Location = new System.Drawing.Point(0, 470);
        pbGround.Name = "pbGround";
        pbGround.Size = new System.Drawing.Size(848, 38);
        pbGround.TabIndex = 7;
        pbGround.TabStop = false;
        // 
        // pbCloud1
        // 
        pbCloud1.BackColor = System.Drawing.Color.FromArgb(112, 197, 206);
        pbCloud1.Location = new System.Drawing.Point(90, 65);
        pbCloud1.Name = "pbCloud1";
        pbCloud1.Size = new System.Drawing.Size(110, 48);
        pbCloud1.TabIndex = 8;
        pbCloud1.TabStop = false;
        pbCloud1.MouseDown += GameArea_MouseDown;
        // 
        // pbCloud2
        // 
        pbCloud2.BackColor = System.Drawing.Color.FromArgb(112, 197, 206);
        pbCloud2.Location = new System.Drawing.Point(370, 95);
        pbCloud2.Name = "pbCloud2";
        pbCloud2.Size = new System.Drawing.Size(130, 54);
        pbCloud2.TabIndex = 9;
        pbCloud2.TabStop = false;
        pbCloud2.MouseDown += GameArea_MouseDown;
        // 
        // pbCloud3
        // 
        pbCloud3.BackColor = System.Drawing.Color.FromArgb(112, 197, 206);
        pbCloud3.Location = new System.Drawing.Point(650, 55);
        pbCloud3.Name = "pbCloud3";
        pbCloud3.Size = new System.Drawing.Size(115, 50);
        pbCloud3.TabIndex = 10;
        pbCloud3.TabStop = false;
        pbCloud3.MouseDown += GameArea_MouseDown;
        // 
        // lblScore
        // 
        lblScore.BackColor = System.Drawing.Color.FromArgb(40, 53, 65);
        lblScore.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblScore.ForeColor = System.Drawing.Color.White;
        lblScore.Location = new System.Drawing.Point(14, 12);
        lblScore.Name = "lblScore";
        lblScore.Size = new System.Drawing.Size(125, 32);
        lblScore.TabIndex = 11;
        lblScore.Text = "SKOR: 0";
        lblScore.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lblHighScore
        // 
        lblHighScore.BackColor = System.Drawing.Color.FromArgb(40, 53, 65);
        lblHighScore.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblHighScore.ForeColor = System.Drawing.Color.FromArgb(253, 224, 71);
        lblHighScore.Location = new System.Drawing.Point(148, 12);
        lblHighScore.Name = "lblHighScore";
        lblHighScore.Size = new System.Drawing.Size(145, 32);
        lblHighScore.TabIndex = 12;
        lblHighScore.Text = "REKOR: 0";
        lblHighScore.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lblLevel
        // 
        lblLevel.BackColor = System.Drawing.Color.FromArgb(40, 53, 65);
        lblLevel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblLevel.ForeColor = System.Drawing.Color.FromArgb(134, 239, 172);
        lblLevel.Location = new System.Drawing.Point(302, 12);
        lblLevel.Name = "lblLevel";
        lblLevel.Size = new System.Drawing.Size(125, 32);
        lblLevel.TabIndex = 13;
        lblLevel.Text = "SEVİYE: 1";
        lblLevel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lblSpeed
        // 
        lblSpeed.BackColor = System.Drawing.Color.FromArgb(40, 53, 65);
        lblSpeed.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        lblSpeed.ForeColor = System.Drawing.Color.FromArgb(191, 219, 254);
        lblSpeed.Location = new System.Drawing.Point(436, 12);
        lblSpeed.Name = "lblSpeed";
        lblSpeed.Size = new System.Drawing.Size(115, 32);
        lblSpeed.TabIndex = 14;
        lblSpeed.Text = "HIZ: 6";
        lblSpeed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lblStatusBanner
        // 
        lblStatusBanner.BackColor = System.Drawing.Color.FromArgb(234, 88, 12);
        lblStatusBanner.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
        lblStatusBanner.ForeColor = System.Drawing.Color.White;
        lblStatusBanner.Location = new System.Drawing.Point(562, 12);
        lblStatusBanner.Name = "lblStatusBanner";
        lblStatusBanner.Size = new System.Drawing.Size(224, 32);
        lblStatusBanner.TabIndex = 15;
        lblStatusBanner.Text = "SEVİYE ATLADINIZ!";
        lblStatusBanner.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        lblStatusBanner.Visible = false;
        // 
        // pnlBottomBar
        // 
        pnlBottomBar.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
        pnlBottomBar.Controls.Add(lblControlsInfo);
        pnlBottomBar.Controls.Add(lblDifficulty);
        pnlBottomBar.Controls.Add(cmbDifficulty);
        pnlBottomBar.Controls.Add(chkSound);
        pnlBottomBar.Controls.Add(btnTopRestart);
        pnlBottomBar.Location = new System.Drawing.Point(0, 508);
        pnlBottomBar.Name = "pnlBottomBar";
        pnlBottomBar.Size = new System.Drawing.Size(800, 52);
        pnlBottomBar.TabIndex = 16;
        // 
        // lblControlsInfo
        // 
        lblControlsInfo.AutoSize = true;
        lblControlsInfo.Font = new System.Drawing.Font("Segoe UI", 9.2F, System.Drawing.FontStyle.Regular);
        lblControlsInfo.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
        lblControlsInfo.Location = new System.Drawing.Point(12, 17);
        lblControlsInfo.Name = "lblControlsInfo";
        lblControlsInfo.Size = new System.Drawing.Size(375, 17);
        lblControlsInfo.TabIndex = 0;
        lblControlsInfo.Text = "Zıpla: [SPACE / ↑ / W / Tık]   |   Duraklat: [P]   |   Yeniden Başlat: [R]";
        // 
        // lblDifficulty
        // 
        lblDifficulty.AutoSize = true;
        lblDifficulty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblDifficulty.ForeColor = System.Drawing.Color.FromArgb(253, 224, 71);
        lblDifficulty.Location = new System.Drawing.Point(418, 16);
        lblDifficulty.Name = "lblDifficulty";
        lblDifficulty.Size = new System.Drawing.Size(52, 17);
        lblDifficulty.TabIndex = 1;
        lblDifficulty.Text = "Zorluk:";
        // 
        // cmbDifficulty
        // 
        cmbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbDifficulty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
        cmbDifficulty.FormattingEnabled = true;
        cmbDifficulty.Items.AddRange(new object[] { "Kolay", "Normal", "Zor" });
        cmbDifficulty.Location = new System.Drawing.Point(474, 12);
        cmbDifficulty.Name = "cmbDifficulty";
        cmbDifficulty.Size = new System.Drawing.Size(92, 25);
        cmbDifficulty.TabIndex = 2;
        cmbDifficulty.TabStop = false;
        cmbDifficulty.SelectedIndexChanged += cmbDifficulty_SelectedIndexChanged;
        // 
        // chkSound
        // 
        chkSound.AutoSize = true;
        chkSound.Checked = true;
        chkSound.CheckState = System.Windows.Forms.CheckState.Checked;
        chkSound.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
        chkSound.ForeColor = System.Drawing.Color.White;
        chkSound.Location = new System.Drawing.Point(582, 15);
        chkSound.Name = "chkSound";
        chkSound.Size = new System.Drawing.Size(88, 21);
        chkSound.TabIndex = 3;
        chkSound.TabStop = false;
        chkSound.Text = "Ses Efekti";
        chkSound.UseVisualStyleBackColor = true;
        chkSound.CheckedChanged += chkSound_CheckedChanged;
        // 
        // btnTopRestart
        // 
        btnTopRestart.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
        btnTopRestart.Cursor = System.Windows.Forms.Cursors.Hand;
        btnTopRestart.FlatAppearance.BorderSize = 0;
        btnTopRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnTopRestart.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnTopRestart.ForeColor = System.Drawing.Color.White;
        btnTopRestart.Location = new System.Drawing.Point(680, 10);
        btnTopRestart.Name = "btnTopRestart";
        btnTopRestart.Size = new System.Drawing.Size(108, 32);
        btnTopRestart.TabIndex = 4;
        btnTopRestart.TabStop = false;
        btnTopRestart.Text = "Yeni Oyun";
        btnTopRestart.UseVisualStyleBackColor = false;
        btnTopRestart.Click += btnRestartGame_Click;
        // 
        // pnlOverlay
        // 
        pnlOverlay.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
        pnlOverlay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        pnlOverlay.Controls.Add(lblOverlayTitle);
        pnlOverlay.Controls.Add(lblOverlayReason);
        pnlOverlay.Controls.Add(pnlOverlayStats);
        pnlOverlay.Controls.Add(btnRestartGame);
        pnlOverlay.Location = new System.Drawing.Point(195, 92);
        pnlOverlay.Name = "pnlOverlay";
        pnlOverlay.Size = new System.Drawing.Size(410, 315);
        pnlOverlay.TabIndex = 17;
        // 
        // lblOverlayTitle
        // 
        lblOverlayTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        lblOverlayTitle.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
        lblOverlayTitle.Location = new System.Drawing.Point(15, 16);
        lblOverlayTitle.Name = "lblOverlayTitle";
        lblOverlayTitle.Size = new System.Drawing.Size(380, 42);
        lblOverlayTitle.TabIndex = 0;
        lblOverlayTitle.Text = "FLAPPY BIRD";
        lblOverlayTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lblOverlayReason
        // 
        lblOverlayReason.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
        lblOverlayReason.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
        lblOverlayReason.Location = new System.Drawing.Point(20, 58);
        lblOverlayReason.Name = "lblOverlayReason";
        lblOverlayReason.Size = new System.Drawing.Size(370, 44);
        lblOverlayReason.TabIndex = 1;
        lblOverlayReason.Text = "Engellere ve zemine çarpmadan ilerleyin!";
        lblOverlayReason.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // pnlOverlayStats
        // 
        pnlOverlayStats.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
        pnlOverlayStats.Controls.Add(lblOverlayScore);
        pnlOverlayStats.Controls.Add(lblOverlayHighScore);
        pnlOverlayStats.Controls.Add(lblOverlayLevel);
        pnlOverlayStats.Location = new System.Drawing.Point(35, 105);
        pnlOverlayStats.Name = "pnlOverlayStats";
        pnlOverlayStats.Size = new System.Drawing.Size(340, 122);
        pnlOverlayStats.TabIndex = 2;
        // 
        // lblOverlayScore
        // 
        lblOverlayScore.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        lblOverlayScore.ForeColor = System.Drawing.Color.White;
        lblOverlayScore.Location = new System.Drawing.Point(15, 14);
        lblOverlayScore.Name = "lblOverlayScore";
        lblOverlayScore.Size = new System.Drawing.Size(310, 28);
        lblOverlayScore.TabIndex = 0;
        lblOverlayScore.Text = "Skorunuz: 0";
        lblOverlayScore.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lblOverlayHighScore
        // 
        lblOverlayHighScore.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
        lblOverlayHighScore.ForeColor = System.Drawing.Color.FromArgb(253, 224, 71);
        lblOverlayHighScore.Location = new System.Drawing.Point(15, 50);
        lblOverlayHighScore.Name = "lblOverlayHighScore";
        lblOverlayHighScore.Size = new System.Drawing.Size(310, 28);
        lblOverlayHighScore.TabIndex = 1;
        lblOverlayHighScore.Text = "En Yüksek Skor: 0";
        lblOverlayHighScore.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lblOverlayLevel
        // 
        lblOverlayLevel.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
        lblOverlayLevel.ForeColor = System.Drawing.Color.FromArgb(134, 239, 172);
        lblOverlayLevel.Location = new System.Drawing.Point(15, 84);
        lblOverlayLevel.Name = "lblOverlayLevel";
        lblOverlayLevel.Size = new System.Drawing.Size(310, 26);
        lblOverlayLevel.TabIndex = 2;
        lblOverlayLevel.Text = "Seviye: 1  |  Zorluk: Normal";
        lblOverlayLevel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // btnRestartGame
        // 
        btnRestartGame.BackColor = System.Drawing.Color.FromArgb(234, 88, 12);
        btnRestartGame.Cursor = System.Windows.Forms.Cursors.Hand;
        btnRestartGame.FlatAppearance.BorderSize = 0;
        btnRestartGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnRestartGame.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        btnRestartGame.ForeColor = System.Drawing.Color.White;
        btnRestartGame.Location = new System.Drawing.Point(35, 245);
        btnRestartGame.Name = "btnRestartGame";
        btnRestartGame.Size = new System.Drawing.Size(340, 48);
        btnRestartGame.TabIndex = 3;
        btnRestartGame.TabStop = false;
        btnRestartGame.Text = "YENİ OYUN BAŞLAT (SPACE / ENTER)";
        btnRestartGame.UseVisualStyleBackColor = false;
        btnRestartGame.Click += btnRestartGame_Click;
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(112, 197, 206);
        ClientSize = new System.Drawing.Size(800, 560);
        Controls.Add(pnlOverlay);
        Controls.Add(lblStatusBanner);
        Controls.Add(lblSpeed);
        Controls.Add(lblLevel);
        Controls.Add(lblHighScore);
        Controls.Add(lblScore);
        Controls.Add(pnlBottomBar);
        Controls.Add(pbGround);
        Controls.Add(pbBird);
        Controls.Add(pbPipeTop1);
        Controls.Add(pbPipeBottom1);
        Controls.Add(pbPipeTop2);
        Controls.Add(pbPipeBottom2);
        Controls.Add(pbPipeTop3);
        Controls.Add(pbPipeBottom3);
        Controls.Add(pbCloud1);
        Controls.Add(pbCloud2);
        Controls.Add(pbCloud3);
        DoubleBuffered = true;
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        KeyPreview = true;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Flappy Bird - Nesne Tabanlı Masaüstü Oyunu";
        Load += Form1_Load;
        KeyDown += Form1_KeyDown;
        KeyUp += Form1_KeyUp;
        PreviewKeyDown += Form1_PreviewKeyDown;
        MouseDown += GameArea_MouseDown;
        ((System.ComponentModel.ISupportInitialize)pbBird).EndInit();
        ((System.ComponentModel.ISupportInitialize)pbPipeTop1).EndInit();
        ((System.ComponentModel.ISupportInitialize)pbPipeBottom1).EndInit();
        ((System.ComponentModel.ISupportInitialize)pbPipeTop2).EndInit();
        ((System.ComponentModel.ISupportInitialize)pbPipeBottom2).EndInit();
        ((System.ComponentModel.ISupportInitialize)pbPipeTop3).EndInit();
        ((System.ComponentModel.ISupportInitialize)pbPipeBottom3).EndInit();
        ((System.ComponentModel.ISupportInitialize)pbGround).EndInit();
        ((System.ComponentModel.ISupportInitialize)pbCloud1).EndInit();
        ((System.ComponentModel.ISupportInitialize)pbCloud2).EndInit();
        ((System.ComponentModel.ISupportInitialize)pbCloud3).EndInit();
        pnlBottomBar.ResumeLayout(false);
        pnlBottomBar.PerformLayout();
        pnlOverlay.ResumeLayout(false);
        pnlOverlayStats.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion
}
