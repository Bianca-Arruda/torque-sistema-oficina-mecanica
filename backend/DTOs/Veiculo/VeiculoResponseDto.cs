using Backend.DTOs.Agendamento;
using Backend.DTOs.Cliente;
using Backend.DTOs.OrdemServico;


namespace Backend.DTOs.Veiculo
{
    public class VeiculoResponseDto
    {
        public int VeiculoId { get; set; }

        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int AnoVeiculo { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string TipoVeiculo { get; set; } = string.Empty;

        public ClienteResumoDto Cliente { get; set; } = new();
        public List<AgendamentoResumoDto> Agendamentos { get; set; } = new();
        public List<OrdemServicoResumoDto> OrdemServicos { get; set; } = new();
    }
}
