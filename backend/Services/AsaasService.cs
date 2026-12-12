using System.Text;
using System.Text.Json;
using Backend.Data;
using Backend.DTOs.Pagamento;
using Backend.Models;
using Backend.Enums;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{
    public class AsaasService : IAsaasService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;

        public AsaasService(
    HttpClient httpClient,
    IConfiguration configuration,
    AppDbContext context)
{
    _httpClient = httpClient;
    _configuration = configuration;
    _context = context;

    _httpClient.DefaultRequestHeaders.Remove("access_token");
    _httpClient.DefaultRequestHeaders.Add(
        "access_token",
        _configuration["Asaas:ApiKey"]);

    _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
        "TorqueApp/1.0 (.NET)");
}

        public async Task<PagamentoResponseDto> CriarPagamentoAsync(
            int ordemServicoId,
            TipoPagamento tipoPagamento,
            int? parcelas)
        {
            var ordem = await _context.OrdemServicos
                .Include(o => o.Cliente)
                    .ThenInclude(c => c.Contato)
                .FirstOrDefaultAsync(o => o.ordemServicoId == ordemServicoId);

            if (ordem == null)
                throw new Exception("Ordem não encontrada.");

            var customerId = await CriarOuObterClienteAsaas(ordem.Cliente);

            var billingType = tipoPagamento switch
            {
                TipoPagamento.Pix => "PIX",
                TipoPagamento.Cartao => "CREDIT_CARD",
                TipoPagamento.CartaoParcelado => "CREDIT_CARD",
                _ => "PIX"
            };

            var paymentBody = new Dictionary<string, object?>
{
    ["customer"] = customerId,
    ["billingType"] = billingType,
    ["value"] = Convert.ToDecimal(ordem.ValorTotalOrdem),
    ["dueDate"] = DateTime.Now.AddDays(7).ToString("yyyy-MM-dd"),
    ["description"] = ordem.NomeServico
};

if (tipoPagamento == TipoPagamento.CartaoParcelado)
{
    paymentBody["installmentCount"] = parcelas;

    var valorTotal = Convert.ToDecimal(ordem.ValorTotalOrdem);

    paymentBody["installmentValue"] = Math.Round(
        valorTotal / (decimal)parcelas!,
        2
    );
}

            var request = new HttpRequestMessage(
    HttpMethod.Post,
    $"{_configuration["Asaas:BaseUrl"]}/payments"
);

request.Headers.Add("access_token", _configuration["Asaas:ApiKey"]);
request.Headers.UserAgent.ParseAdd("TorqueApp/1.0 (.NET)");

request.Content = new StringContent(
    JsonSerializer.Serialize(paymentBody),
    Encoding.UTF8,
    "application/json"
);

var response = await _httpClient.SendAsync(request);

            var content = await response.Content.ReadAsStringAsync();

if (!response.IsSuccessStatusCode)
{
    throw new Exception($"Asaas erro: {content}");
}

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            var paymentId = doc.RootElement.GetProperty("id").GetString();
            var invoiceUrl = doc.RootElement.GetProperty("invoiceUrl").GetString();

            string? pixQr = null;
            string? pixCopiaCola = null;

            if (tipoPagamento == TipoPagamento.Pix)
            {
                var pixResponse = await _httpClient.GetAsync(
                    $"{_configuration["Asaas:BaseUrl"]}/payments/{paymentId}/pixQrCode");

                var pixJson = await pixResponse.Content.ReadAsStringAsync();
                using var pixDoc = JsonDocument.Parse(pixJson);

                pixQr = pixDoc.RootElement.GetProperty("encodedImage").GetString();
                pixCopiaCola = pixDoc.RootElement.GetProperty("payload").GetString();
            }

            var pagamento = new Pagamento
            {
                OrdemServicoId = ordem.ordemServicoId,
                AsaasPaymentId = paymentId!,
                InvoiceUrl = invoiceUrl,
                PixQrCode = pixQr,
                PixCopiaCola = pixCopiaCola,
                Valor = ordem.ValorTotalOrdem,
                TipoPagamento = tipoPagamento,
                InstallmentCount = parcelas,
                BillingType = billingType
            };

            _context.Pagamentos.Add(pagamento);
            await _context.SaveChangesAsync();

            return new PagamentoResponseDto
            {
                InvoiceUrl = invoiceUrl!,
                PixQrCode = pixQr ?? "",
                PixCopiaCola = pixCopiaCola ?? ""
            };
        }
        private async Task<string> CriarOuObterClienteAsaas(Cliente cliente)
{
    var cpf = new string(cliente.Contato?.Cpf?.Where(char.IsDigit).ToArray() ?? Array.Empty<char>());
    var telefone = new string(cliente.Contato?.Telefone?.Where(char.IsDigit).ToArray() ?? Array.Empty<char>());

    var body = new
    {
        name = cliente.Nome?.Trim(),
        cpfCnpj = string.IsNullOrWhiteSpace(cpf) ? null : cpf,
        email = cliente.Contato?.Email?.Trim(),
        mobilePhone = string.IsNullOrWhiteSpace(telefone) ? null : telefone
    };

    var request = new HttpRequestMessage(
        HttpMethod.Post,
        $"{_configuration["Asaas:BaseUrl"]}/customers"
    );

    request.Headers.Add("access_token", _configuration["Asaas:ApiKey"]);
    request.Headers.UserAgent.ParseAdd("TorqueApp/1.0 (.NET)");

    request.Content = new StringContent(
        JsonSerializer.Serialize(body),
        Encoding.UTF8,
        "application/json"
    );

    var response = await _httpClient.SendAsync(request);
    var content = await response.Content.ReadAsStringAsync();

    if (!response.IsSuccessStatusCode)
        throw new Exception($"Erro Asaas: {content} | Payload: {JsonSerializer.Serialize(body)}");

    using var doc = JsonDocument.Parse(content);
    return doc.RootElement.GetProperty("id").GetString()!;
}
    }
}