using System.Net.Http.Headers;
using WebUI.TokenServices;

namespace WebUI.Helpers
{
    public static class HttpClientInstance
    {
        public static HttpClient CreateClient()
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri("https://localhost:7228/api/");
            return client;
        }
    }
}
