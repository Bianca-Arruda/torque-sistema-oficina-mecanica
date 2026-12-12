using Backend.DTOs.Contato;
using Backend.DTOs.Endereco;
using Backend.DTOs.OrdemServico;
using Backend.Enums;

namespace Backend.DTOs.Funcionario
{
    public class FuncionarioResponseDto
    {
        public int FuncionarioId { get; set; }

        public string Nome { get; set; } = string.Empty;

        public CargoFuncionario Cargo { get; set; }
        
        public ContatoDto? Contato { get; set; }

        public EnderecoDto? Endereco { get; set; }

        public List<OrdemServicoResumoDto> OrdemServicos { get; set; } = new();
    }
}
