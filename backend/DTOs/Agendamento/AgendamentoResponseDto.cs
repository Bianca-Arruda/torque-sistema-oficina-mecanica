using Backend.DTOs.Cliente;
using Backend.DTOs.Veiculo;

namespace Backend.DTOs.Agendamento
{
    public class AgendamentoResponseDto
    {
        public int AgendamentoId { get; set; }

        public string ServicoDesejado { get; set; } = string.Empty;

        public DateTime DataHoraAgendamento { get; set; }

        public string StatusAgendamento { get; set; } = string.Empty;

        public ClienteResumoDto Cliente { get; set; } = new();
        public VeiculoResumoDto Veiculo { get; set; } = new();
    }
}
