using Backend.DTOs.Cliente;
using Backend.DTOs.Veiculo;

namespace Backend.DTOs.Agendamento
{
    public class AgendamentoResumoDto
    {
        public int AgendamentoId { get; set; }
        public DateTime DataHoraAgendamento { get; set; }
        public string ServicoDesejado { get; set; } = string.Empty;
        public string StatusAgendamento { get; set; } = string.Empty;
    }
}
