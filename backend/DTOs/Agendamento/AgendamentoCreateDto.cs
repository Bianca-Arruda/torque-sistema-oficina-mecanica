using System.ComponentModel.DataAnnotations;
using Backend.DTOs.Cliente;
using Backend.DTOs.Veiculo;
using Backend.DTOs.Funcionario;

namespace Backend.DTOs.Agendamento
{
    public class AgendamentoCreateDto
    {
        [Required]
        [MaxLength(150)]
        public string ServicoDesejado { get; set; } = string.Empty;

        [Required]
        public DateTime DataHoraAgendamento { get; set; }

        [Required]
        [MaxLength(50)]
        public string StatusAgendamento { get; set; } = string.Empty;

        [Required]
        public int ClienteId { get; set; }

        [Required]
        public int VeiculoId { get; set; }
    }
}
