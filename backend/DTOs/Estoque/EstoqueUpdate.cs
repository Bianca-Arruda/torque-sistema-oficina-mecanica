using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs.Estoque
{
    public class EstoqueUpdateDto
    {
        [Required]
        [MaxLength(150)]
        public string NomePeca { get; set; } = string.Empty;

        public string? CodigoReferenciaPeca { get; set; }

        public int? QuantidadeDisponivelPeca { get; set; }

        public decimal? PrecoUnitarioPeca { get; set; }

        [Required]
        public int FornecedorId { get; set; }
    }
}
