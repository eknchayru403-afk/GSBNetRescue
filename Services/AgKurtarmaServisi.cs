using System.Diagnostics;

namespace GSBNetRescue.Services
{
    public class AgKurtarmaServisi
    {
        // Arayüzü dondurmadan komutları sırayla çalıştırır ve durumu IProgress ile bildirir
        public async Task AgiKurtarAsync(IProgress<string> durumBildirici)
        {
            durumBildirici.Report("🧹 DNS önbelleği temizleniyor...");
            await KomutCalistirAsync("ipconfig /flushdns");

            durumBildirici.Report("📡 Mevcut IP adresi bırakılıyor...");
            await KomutCalistirAsync("ipconfig /release");

            durumBildirici.Report("🔄 Yeni IP adresi alınıyor...");
            await KomutCalistirAsync("ipconfig /renew");

            durumBildirici.Report("🌐 GSB WiFi giriş ekranı tetikleniyor...");
            GsbGirisSayfasiniAc();

            durumBildirici.Report("✅ İşlem tamamlandı! Bağlantını kontrol edebilirsin.");
        }

        private async Task KomutCalistirAsync(string komut)
        {
            await Task.Run(() =>
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = $"/c {komut}",
                    CreateNoWindow = true,      // Siyah CMD penceresi açılmasın
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };

                using var process = Process.Start(startInfo);
                process?.WaitForExit();
            });
        }

        // Tarayıcıyı doğrudan GSB WiFi giriş adresine yönlendirir
        public void GsbGirisSayfasiniAc()
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "http://wifi.gsb.gov.tr",
                UseShellExecute = true
            });
        }
    }
}