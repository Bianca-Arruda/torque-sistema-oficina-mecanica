using System.ComponentModel.DataAnnotations;
using Backend.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.DTOs.OrdemServico
{
    public class OrdemServicoCreateDto
    {
        [Required]
        [MaxLength(150)]
        public string NomeServico { get; set; } = string.Empty;

        [Required]
        public DateTime? DataAbertura { get; set; }

        [Required]
        public DateTime? DataPrevisaoConclusao { get; set; }

        [Required]
        [Column("status_ordem")]
        public StatusOrdem StatusOrdem { get; set; }
       
        [Required]
        public decimal ValorTotalOrdem { get; set; }

        public string? Observacao { get; set; }

        [Required]
        public int ClienteId { get; set; }

        [Required]
        public int VeiculoId { get; set; }

        [Required]
        public int FuncionarioId { get; set; }
    }
}
