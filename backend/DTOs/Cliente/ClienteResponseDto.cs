using Backend.DTOs.Contato;
using Backend.DTOs.Endereco;   
using Backend.DTOs.Agendamento;
using Backend.DTOs.Veiculo;
using Backend.DTOs.OrdemServico;

namespace Backend.DTOs.Cliente
{
    public class ClienteResponseDto
    {
        public int ClienteId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public ContatoDto Contato { get; set; } = new();
        public EnderecoDto Endereco { get; set; } = new();

        public List<VeiculoResumoDto> Veiculos { get; set; } = new();
        public List<AgendamentoResumoDto> Agendamentos { get; set; } = new();
        public List<OrdemServicoResumoDto> OrdemServicos { get; set; } = new();
    }
}
