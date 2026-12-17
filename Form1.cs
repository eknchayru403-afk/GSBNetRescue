using GSBNetRescue.Services;

namespace GSBNetRescue
{
    public partial class Form1 : Form
    {
        private readonly AgTeshisServisi _teshisServisi = new();
        private readonly AgKurtarmaServisi _kurtarmaServisi = new();

        private Label lblDurum = null!;
        private Button btnKontrol = null!;
        private Button btnKurtar = null!;
        private ListBox lstLog = null!;

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
            this.Load += Form1_Load;
        }

        private void ArayuzuOlustur()
        {
            // Pencere ayarları
            this.Text = "GSBNetRescue - Yurt WiFi Asistanı";
            this.Size = new Size(520, 420);
            this.MinimumSize = new Size(460, 360);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // Durum Başlığı
            lblDurum = new Label
            {
                Text = "🟡 Bağlantı kontrol ediliyor...",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.DarkOrange,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 55,
                Padding = new Padding(10)
            };

            // Butonlar için üst panel
            var pnlButonlar = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 1,
                Dock = DockStyle.Top,
                Height = 55,
                Padding = new Padding(15, 5, 15, 10)
            };
            pnlButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            pnlButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));

            btnKontrol = new Button
            {
                Text = "🔍 Durumu Kontrol Et",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(40, 40, 40),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 8, 0)
            };
            btnKontrol.FlatAppearance.BorderColor = Color.LightGray;
            btnKontrol.Click += btnKontrol_Click;

            btnKurtar = new Button
            {
                Text = "🚀 Ağı Kurtar & Girişi Aç",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(34, 139, 94),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(8, 0, 0, 0)
            };
            btnKurtar.FlatAppearance.BorderSize = 0;
            btnKurtar.Click += btnKurtar_Click;

            pnlButonlar.Controls.Add(btnKontrol, 0, 0);
            pnlButonlar.Controls.Add(btnKurtar, 1, 0);

            // Canlı Log Kutusu
            var pnlLog = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15, 0, 15, 15)
            };

            lstLog = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9.5f),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(45, 55, 72),
                BorderStyle = BorderStyle.FixedSingle
            };

            pnlLog.Controls.Add(lstLog);

            // Elemanları forma ekle (Dock sırası alttan üste doğru önemlidir)
            this.Controls.Add(pnlLog);
            this.Controls.Add(pnlButonlar);
            this.Controls.Add(lblDurum);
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
            lblDurum.Text = "🔄 Ağ onarılıyor...";
            lblDurum.ForeColor = Color.DarkOrange;

            var ilerleme = new Progress<string>(mesaj =>
            {
                LogEkle(mesaj);
            });

            await _kurtarmaServisi.AgiKurtarAsync(ilerleme);
            await DurumuKontrolEtAsync();

            btnKurtar.Enabled = true;
            btnKontrol.Enabled = true;
        }

        private async Task DurumuKontrolEtAsync()
        {
            bool internetVar = await _teshisServisi.InternetVarMiAsync();

            if (internetVar)
            {
                lblDurum.Text = "🟢 İnternet Bağlantısı Aktif";
                lblDurum.ForeColor = Color.SeaGreen;
                LogEkle("İnternet bağlantısı normal çalışıyor.");
            }
            else
            {
                bool gsbGiris = await _teshisServisi.GsbGirisGerekliMiAsync();
                if (gsbGiris)
                {
                    lblDurum.Text = "🟡 GSB WiFi Girişi Gerekli";
                    lblDurum.ForeColor = Color.DarkOrange;
                    LogEkle("Oturum düşmüş! GSB giriş ekranı bekleniyor.");
                }
                else
                {
                    lblDurum.Text = "🔴 İnternet Bağlantısı Yok";
                    lblDurum.ForeColor = Color.Crimson;
                    LogEkle("İnternete erişilemiyor. 'Ağı Kurtar'ı deneyebilirsin.");
                }
            }
        }

        private void LogEkle(string mesaj)
        {
            string zaman = DateTime.Now.ToString("HH:mm:ss");
            lstLog.Items.Add($"[{zaman}] {mesaj}");
            lstLog.TopIndex = lstLog.Items.Count - 1;
        }
    }
}