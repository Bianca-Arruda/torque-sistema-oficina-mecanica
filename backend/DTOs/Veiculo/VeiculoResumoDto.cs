using Backend.DTOs.Agendamento;
using Backend.DTOs.Cliente;

namespace Backend.DTOs.Veiculo
{
    public class VeiculoResumoDto
    {
        public int VeiculoId { get; set; }
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int AnoVeiculo { get; set; }

        public string Placa { get; set; } = string.Empty;
        public string TipoVeiculo { get; set; } = string.Empty;
    }
}
