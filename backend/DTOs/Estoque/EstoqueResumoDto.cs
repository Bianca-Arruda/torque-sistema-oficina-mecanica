using Backend.DTOs.Fornecedor;

namespace Backend.DTOs.Estoque
{
    public class EstoqueResumoDto
    {
        public string NomePeca { get; set; } = string.Empty;
        public int? QuantidadeDisponivelPeca { get; set; }
        public decimal? PrecoUnitarioPeca { get; set; }
    }
}
