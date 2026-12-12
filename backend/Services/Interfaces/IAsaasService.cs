using Backend.DTOs.Pagamento;
using Backend.Enums;

namespace Backend.Services.Interfaces
{
    public interface IAsaasService
    {
        Task<PagamentoResponseDto> CriarPagamentoAsync(
            int ordemServicoId,
            TipoPagamento tipoPagamento,
            int? parcelas);
    }
}