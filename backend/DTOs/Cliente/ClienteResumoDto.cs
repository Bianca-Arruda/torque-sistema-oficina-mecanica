using Backend.DTOs.Veiculo;
using Backend.DTOs.Agendamento;
using Backend.DTOs.OrdemServico;


namespace Backend.DTOs.Cliente
{
    public class ClienteResumoDto
    {
        public int ClienteId { get; set; }
        public string Nome { get; set; } = string.Empty;
    }
}
