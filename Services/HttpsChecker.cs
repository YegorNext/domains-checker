namespace WebApplication1.Services
{
    public class HttpsChecker : IHttpsChecker
    {
        private readonly HttpClient _httpClient;

        public HttpsChecker(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.Timeout = TimeSpan.FromSeconds(15);
        }

        public async Task<HttpsCheckResult> CheckAsync(string domain)
        {
            var result = new HttpsCheckResult
            {
                Domain = domain
            };

            try
            {
                if (!domain.StartsWith("https://"))
                    domain = $"https://{domain}";

                var response = await _httpClient.GetAsync(domain);

                result.IsHttpsAvailable = true;
                result.StatusCode = (int)response.StatusCode;
            }
            catch (Exception ex)
            {
                result.IsHttpsAvailable = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }
    }
}
