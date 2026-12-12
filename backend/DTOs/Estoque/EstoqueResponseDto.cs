using Backend.DTOs.Fornecedor;

namespace Backend.DTOs.Estoque
{
    public class EstoqueResponseDto
    {
        public int EstoqueId { get; set; }

        public string NomePeca { get; set; } = string.Empty;

        public string? CodigoReferenciaPeca { get; set; }

        public int? QuantidadeDisponivelPeca { get; set; }

        public decimal? PrecoUnitarioPeca { get; set; }

        public FornecedorResumoDto Fornecedor { get; set; } = new();
    }
}
