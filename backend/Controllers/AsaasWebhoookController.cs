using Backend.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/webhooks/asaas")]
    public class AsaasWebhookController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AsaasWebhookController(
            AppDbContext context,
            IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        
        [HttpPost]
public async Task<IActionResult> Receber([FromBody] JsonElement payload)
{
    var tokenRecebido = Request.Headers
        .FirstOrDefault(x => x.Key.ToLower() == "asaas-access-token")
        .Value.ToString();

    if (tokenRecebido != _config["Asaas:WebhookToken"])
        return Unauthorized();

    string evento = payload.GetProperty("event").GetString()!;
    string paymentId = payload.GetProperty("payment").GetProperty("id").GetString()!;

    var pagamento = await _context.Pagamentos
        .Include(p => p.OrdemServico)
        .FirstOrDefaultAsync(p => p.AsaasPaymentId == paymentId);

    if (pagamento == null)
        return Ok();

    if (pagamento.OrdemServico == null)
        return Ok();

    switch (evento)
    {
        case "PAYMENT_RECEIVED":
        case "PAYMENT_CONFIRMED":

            pagamento.Status = "PAID";
            //pagamento.OrdemServico.StatusOrdem = Backend.Models.Enums.StatusOrdem.Concluido;
            break;

        case "PAYMENT_OVERDUE":
            pagamento.Status = "OVERDUE";
            break;

        case "PAYMENT_DELETED":
            pagamento.Status = "CANCELLED";
            break;
    }

    await _context.SaveChangesAsync();
    return Ok();
}
    }
}