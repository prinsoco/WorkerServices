using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using Newtonsoft.Json;
using ApiWorkerService.Entities;

namespace ApiWorkerService.Services
{
    public class ApiClientService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ApiClientService> _logger;

        public ApiClientService(HttpClient httpClient, ILogger<ApiClientService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<Hora> DataParametro()
        {
            try
            {
                var response = await _httpClient.GetAsync("https://api.medicare-soft.com/api/Parametros/getById/32");

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Error en API: {Status}", response.StatusCode);
                    return null;
                }
                else
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    if(result != null)
                    {
                        return JsonConvert.DeserializeObject<Hora>(result);
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error consumiendo API");
                return null;
            }
        }

        public async Task<string?> PostDataAsync()
        {
            try
            {
                var url = "https://api.medicare-soft.com/api/Cita/fidelizacion_citas";
                string json = string.Empty;
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(url, content);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Error en API: {Status}", response.StatusCode);
                    return null;
                }

                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error consumiendo API POST");
                return null;
            }
        }
    }
}
