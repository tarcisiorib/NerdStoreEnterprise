using Microsoft.Extensions.Options;
using NSE.Compras.BFF.Extensions;
using System;
using System.Net.Http;

namespace NSE.Compras.BFF.Services
{
    public interface IPedidoService
    {

    }

    public class PedidoService : Service, IPedidoService
    {
        private readonly HttpClient _httpClient;

        public PedidoService(HttpClient httpClient, IOptions<AppServiceSettings> settings)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri(settings.Value.PedidoUrl);
        }
    }
}
