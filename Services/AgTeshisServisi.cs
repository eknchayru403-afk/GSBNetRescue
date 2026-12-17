using System.Net.NetworkInformation;

namespace GSBNetRescue.Services
{
    public class AgTeshisServisi
    {
        // İnternet bağlantısını kontrol eder
        public async Task<bool> InternetVarMiAsync()
        {
            try
            {
                using Ping ping = new Ping();
                // Google DNS'e kısa bir ping atarak gerçekten internete çıkabiliyor muyuz bakıyoruz
                PingReply reply = await ping.SendPingAsync("8.8.8.8", 2000);
                return reply.Status == IPStatus.Success;
            }
            catch
            {
                return false;
            }
        }

        // GSB Captive Portal (giriş ekranı) yönlendirmesi var mı kontrol eder
        public async Task<bool> GsbGirisGerekliMiAsync()
        {
            try
            {
                using HttpClient client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(3);

                // Windows'un kendi bağlantı kontrol adresini kullanıyoruz
                string sonuc = await client.GetStringAsync("http://www.msftconnecttest.com/connecttest.txt");

                // Eğer dönen cevap "Microsoft Connect Test" değilse, bir giriş ekranına (GSB) yönlendiriliyoruz demektir
                return !sonuc.Contains("Microsoft Connect Test");
            }
            catch
            {
                return false;
            }
        }
    }
}