using GSBNetRescue.Services;

namespace GSBNetRescue
{
    public partial class Form1 : Form
    {
        private readonly AgTeshisServisi _teshisServisi = new();
        private readonly AgKurtarmaServisi _kurtarmaServisi = new();

        private Panel pnlDurumKarti = null!;
        private Label lblDurum = null!;
        private Label lblAltBilgi = null!;
        private Button btnKontrol = null!;
        private Button btnKurtar = null!;
        private Button btnTemizle = null!;
        private ProgressBar prgIslem = null!;
        private ListBox lstLog = null!;

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
            this.Load += Form1_Load;
        }

        private void ArayuzuOlustur()
        {
            // Ana pencere ayarları
            this.Text = "🚀 GSBNetRescue - Yurt WiFi Asistanı";
            this.Size = new Size(580, 480);
            this.MinimumSize = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(241, 245, 249); // Ferah açık gri-mavi arka plan

            // 1. Renkli Üst Başlık Bandı
            var pnlBaslik = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Color.FromArgb(30, 41, 59), // Koyu lacivert-antrasit
                Padding = new Padding(20, 10, 20, 10)
            };

            var lblUygulamaAdi = new Label
            {
                Text = "⚡ GSBNetRescue",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(18, 10)
            };

            var lblSlogan = new Label
            {
                Text = "KYK / GSB WiFi Bağlantı Kurtarma & Durum Asistanı",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = Color.FromArgb(148, 163, 184),
                AutoSize = true,
                Location = new Point(22, 40)
            };

            pnlBaslik.Controls.Add(lblUygulamaAdi);
            pnlBaslik.Controls.Add(lblSlogan);

            // 2. Dinamik Renkli Durum Kartı
            var pnlDurumDis = new Panel
            {
                Dock = DockStyle.Top,
                Height = 82,
                Padding = new Padding(18, 12, 18, 4)
            };

            pnlDurumKarti = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(254, 243, 199), // Başlangıçta yumuşak sarı
                Padding = new Padding(15, 8, 15, 8)
            };

            lblDurum = new Label
            {
                Text = "🟡 Bağlantı kontrol ediliyor...",
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(146, 64, 14),
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 28,
                TextAlign = ContentAlignment.MiddleLeft
            };

            lblAltBilgi = new Label
            {
                Text = "Ağ durumu ve GSB giriş yönlendirmesi test ediliyor.",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(120, 53, 15),
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            pnlDurumKarti.Controls.Add(lblAltBilgi);
            pnlDurumKarti.Controls.Add(lblDurum);
            pnlDurumDis.Controls.Add(pnlDurumKarti);

            // 3. Butonlar Paneli
            var pnlButonlar = new TableLayoutPanel
            {
                ColumnCount = 3,
                RowCount = 1,
                Dock = DockStyle.Top,
                Height = 58,
                Padding = new Padding(18, 6, 18, 8)
            };
            pnlButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            pnlButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
            pnlButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16));

            btnKontrol = new Button
            {
                Text = "🔍 Durumu Kontrol Et",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(59, 130, 246), // Canlı mavi
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 6, 0)
            };
            btnKontrol.FlatAppearance.BorderSize = 0;
            btnKontrol.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btnKontrol.Click += btnKontrol_Click;

            btnKurtar = new Button
            {
                Text = "🚀 Ağı Kurtar && Girişi Aç",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(16, 185, 129), // Canlı zümrüt yeşili
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(4, 0, 6, 0)
            };
            btnKurtar.FlatAppearance.BorderSize = 0;
            btnKurtar.FlatAppearance.MouseOverBackColor = Color.FromArgb(5, 150, 105);
            btnKurtar.Click += btnKurtar_Click;

            btnTemizle = new Button
            {
                Text = "🗑️",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.FromArgb(51, 65, 85),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(4, 0, 0, 0)
            };
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.FlatAppearance.MouseOverBackColor = Color.FromArgb(203, 213, 225);
            btnTemizle.Click += (s, e) => lstLog.Items.Clear();

            pnlButonlar.Controls.Add(btnKontrol, 0, 0);
            pnlButonlar.Controls.Add(btnKurtar, 1, 0);
            pnlButonlar.Controls.Add(btnTemizle, 2, 0);

            // 4. İlerleme Çubuğu (Normalde gizli, işlem sırasında görünür)
            var pnlProgress = new Panel
            {
                Dock = DockStyle.Top,
                Height = 10,
                Padding = new Padding(18, 0, 18, 4)
            };

            prgIslem = new ProgressBar
            {
                Dock = DockStyle.Fill,
                Style = ProgressBarStyle.Marquee,
                MarqueeAnimationSpeed = 25,
                Visible = false
            };
            pnlProgress.Controls.Add(prgIslem);

            // 5. Modern Koyu Terminal Log Kutusu
            var pnlLog = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18, 4, 18, 16)
            };

            lstLog = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9.5f),
                BackColor = Color.FromArgb(15, 23, 42), // Koyu gece mavisi
                ForeColor = Color.FromArgb(134, 239, 172), // Soft neon yeşil yazı
                BorderStyle = BorderStyle.None,
                IntegralHeight = false
            };

            pnlLog.Controls.Add(lstLog);

            // Kontrolleri forma ekle (Dock sırası alttan üste)
            this.Controls.Add(pnlLog);
            this.Controls.Add(pnlProgress);
            this.Controls.Add(pnlButonlar);
            this.Controls.Add(pnlDurumDis);
            this.Controls.Add(pnlBaslik);
        }

        private async void Form1_Load(object? sender, EventArgs e)
        {
            await DurumuKontrolEtAsync();
        }

        private async void btnKontrol_Click(object? sender, EventArgs e)
        {
            await DurumuKontrolEtAsync();
        }

        private async void btnKurtar_Click(object? sender, EventArgs e)
        {
            btnKurtar.Enabled = false;
            btnKontrol.Enabled = false;
            prgIslem.Visible = true;

            DurumKartiniGuncelle(
                "🔄 Ağ onarılıyor...",
                "DNS temizleniyor, IP yenileniyor ve GSB giriş sayfası tetikleniyor.",
                Color.FromArgb(219, 234, 254), // Yumuşak mavi
                Color.FromArgb(30, 64, 175)
            );

            var ilerleme = new Progress<string>(mesaj =>
            {
                LogEkle(mesaj);
            });

            await _kurtarmaServisi.AgiKurtarAsync(ilerleme);
            await DurumuKontrolEtAsync();

            prgIslem.Visible = false;
            btnKurtar.Enabled = true;
            btnKontrol.Enabled = true;
        }

        private async Task DurumuKontrolEtAsync()
        {
            bool internetVar = await _teshisServisi.InternetVarMiAsync();

            if (internetVar)
            {
                DurumKartiniGuncelle(
                    "🟢 İnternet Bağlantısı Aktif",
                    "Her şey yolunda! İnternete sorunsuz erişebiliyorsun.",
                    Color.FromArgb(209, 250, 229), // Ferah yeşil
                    Color.FromArgb(6, 95, 70)
                );
                LogEkle("✅ İnternet bağlantısı normal çalışıyor.");
            }
            else
            {
                bool gsbGiris = await _teshisServisi.GsbGirisGerekliMiAsync();
                if (gsbGiris)
                {
                    DurumKartiniGuncelle(
                        "🟡 GSB WiFi Girişi Gerekli",
                        "Oturumun düşmüş. 'Ağı Kurtar & Girişi Aç' butonuna basabilirsin.",
                        Color.FromArgb(254, 243, 199), // Yumuşak sarı
                        Color.FromArgb(146, 64, 14)
                    );
                    LogEkle("⚠️ Oturum düşmüş! GSB giriş ekranı bekleniyor.");
                }
                else
                {
                    DurumKartiniGuncelle(
                        "🔴 İnternet Bağlantısı Yok",
                        "Sunuculara ulaşılamıyor. Ağ kurtarma işlemini deneyebilirsin.",
                        Color.FromArgb(254, 226, 226), // Yumuşak kırmızı
                        Color.FromArgb(153, 27, 27)
                    );
                    LogEkle("❌ İnternete erişilemiyor. 'Ağı Kurtar'ı deneyebilirsin.");
                }
            }
        }

        private void DurumKartiniGuncelle(string baslik, string altBilgi, Color arkaPlan, Color yaziRengi)
        {
            pnlDurumKarti.BackColor = arkaPlan;
            lblDurum.Text = baslik;
            lblDurum.ForeColor = yaziRengi;
            lblAltBilgi.Text = altBilgi;
            lblAltBilgi.ForeColor = yaziRengi;
        }

        private void LogEkle(string mesaj)
        {
            string zaman = DateTime.Now.ToString("HH:mm:ss");
            lstLog.Items.Add($"[{zaman}] {mesaj}");
            lstLog.TopIndex = lstLog.Items.Count - 1;
        }
    }
}