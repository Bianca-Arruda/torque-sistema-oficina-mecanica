using System.ComponentModel.DataAnnotations;
using Backend.Enums;
using Backend.DTOs.Pagamento;

namespace Backend.DTOs.Pagamento
{
    public class CriarPagamentoDto
    {
        public int OrdemServicoId { get; set; }

        public TipoPagamento TipoPagamento { get; set; }

        public int? Parcelas { get; set; }
    }
}