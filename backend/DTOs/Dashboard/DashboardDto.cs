
namespace Backend.DTOs.Dashboard
{
    public class DashboardDto
    {
        public DashboardResumoDto Resumo { get; set; } = new();
        public List<AgendamentoChartDto> Agendamentos { get; set; } = new();

        public List<OrdensStatusDto> OrdensStatus { get; set; } = new();

        public List<ProximoAgendamentoDto> ProximosAgendamentos { get; set; } = new();

        public List<EstoqueAlertaDto> EstoqueAlertas { get; set; } = new();
    }

    public class AgendamentoChartDto
    {
        public DateTime Date { get; set; }

        public int Agendados { get; set; }

        public int Concluidos { get; set; }
    }

    public class OrdensStatusDto
    {
        public string Status { get; set; } = string.Empty;

        public int Total { get; set; }
    }

    public class ProximoAgendamentoDto
    {
        public string Horario { get; set; } = string.Empty;

        public string Cliente { get; set; } = string.Empty;

        public string Veiculo { get; set; } = string.Empty;

        public string Servico { get; set; } = string.Empty;

        public string Mecanico { get; set; } = string.Empty;
    }

    public class EstoqueAlertaDto
    {
        public string Item { get; set; } = string.Empty;

        public int Atual { get; set; }

        public int Minimo { get; set; }

        public string Nivel { get; set; } = string.Empty;
    }
}
