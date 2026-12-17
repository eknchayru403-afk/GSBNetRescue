using System.Net.NetworkInformation;

namespace GSBNetRescue.Services
{
    public class AgTeshisServisi
    {
        // Ping yerine doğrudan HTTP isteği ile interneti kontrol eder (GSB firewall'una takılmaz)
        public async Task<bool> InternetVarMiAsync()
        {
            try
            {
                using HttpClient client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(4);

                // Google'ın bağlantı test adresi: İnternet varsa HTTP 204 (No Content) döner
                HttpResponseMessage response = await client.GetAsync("http://clients3.google.com/generate_204");
                return response.StatusCode == System.Net.HttpStatusCode.NoContent;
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

                string sonuc = await client.GetStringAsync("http://www.msftconnecttest.com/connecttest.txt");
                return !sonuc.Contains("Microsoft Connect Test");
            }
            catch
            {
                return false;
            }
        }
    }
}