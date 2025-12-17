using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Calculadora.Models;

namespace Calculadora.Services
{
    public class CalculationService
    {
        private readonly HttpClient _client;
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly string _apiKey;
        private const string ResourcePath = "api/Calculadora";

        public CalculationService(IConfiguration configuration)
        {
            _apiKey = configuration["AppSettings:ApiKey"] ?? "GUTV5945";
            var baseUrl = configuration["AppSettings:ApiBaseUrl"] ?? "http://intranet.pekus.com.br/calcapi";

            var handler = new HttpClientHandler();

#if DEBUG
            // Em desenvolvimento, ignora problemas de certificado/SSL da API externa
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
#endif

            _client = new HttpClient(handler)
            {
                BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/")
            };

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = null,
                DefaultIgnoreCondition = JsonIgnoreCondition.Never
            };
        }

        public async Task<int> PostCalculationAsync(CalculationRequestModel request)
        {
            var url = $"{ResourcePath}?apikey={_apiKey}";
            var response = await _client.PostAsJsonAsync(url, request, _jsonOptions);
            response.EnsureSuccessStatusCode();

            // 1) Tenta primeiro deserializar como CalculationResponseModel (retorno padrão da API)
            try
            {
                var createdModel = await response.Content.ReadFromJsonAsync<CalculationResponseModel>(_jsonOptions);
                if (createdModel != null && createdModel.Id > 0)
                    return createdModel.Id;
            }
            catch { }

            // 2) Fallback: tenta ler um JSON genérico com campo id / Id
            try
            {
                var created = await response.Content.ReadFromJsonAsync<Dictionary<string, JsonElement>>(_jsonOptions);
                if (created != null)
                {
                    if (created.TryGetValue("id", out var idEl) || created.TryGetValue("Id", out idEl))
                    {
                        if (idEl.ValueKind == JsonValueKind.Number && idEl.TryGetInt32(out var id))
                            return id;
                    }
                }
            }
            catch { }

            // 3) Última tentativa: resposta inteira como int?
            try
            {
                var maybeInt = await response.Content.ReadFromJsonAsync<int?>();
                if (maybeInt.HasValue && maybeInt.Value > 0)
                    return maybeInt.Value;
            }
            catch { }

            // 4) Se a API não devolver o ID no corpo, busca o último registro salvo via GET
            try
            {
                var all = await GetAllAsync();
                var candidate = all
                    .Where(x =>
                        x.ValueA == request.ValueA &&
                        x.ValueB == request.ValueB &&
                        x.Result == request.Result &&
                        string.Equals(x.Operation, request.Operation, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(x => x.CalculationDate)
                    .FirstOrDefault();

                if (candidate != null && candidate.Id > 0)
                    return candidate.Id;
            }
            catch { }

            return 0;
        }

        public async Task<List<CalculationResponseModel>> GetAllAsync()
        {
            var url = $"{ResourcePath}?apikey={_apiKey}";
            var results = await _client.GetFromJsonAsync<List<CalculationResponseModel>>(url, _jsonOptions);
            return results ?? new List<CalculationResponseModel>();
        }

        public async Task DeleteAsync(int id)
        {
            var url = $"{ResourcePath}?apikey={_apiKey}&id={id}";
            var resp = await _client.DeleteAsync(url);
            resp.EnsureSuccessStatusCode();
        }
    }
}
