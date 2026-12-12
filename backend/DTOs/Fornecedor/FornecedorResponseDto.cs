using Backend.DTOs.Contato;
using Backend.DTOs.Endereco;
using Backend.DTOs.Estoque;

namespace Backend.DTOs.Fornecedor
{
    public class FornecedorResponseDto
    {
        public int FornecedorId { get; set; }

        public string RazaoSocial { get; set; } = string.Empty;

        public string NomeFantasia { get; set; } = string.Empty;

        public EnderecoDto Endereco { get; set; } = null!;

        public ContatoDto Contato { get; set; } = null!;

        public List<EstoqueResumoDto> Estoques { get; set; } = new();
    }
}
