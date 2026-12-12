using Backend.DTOs.Contato;
using Backend.DTOs.Endereco; 

namespace Backend.DTOs.Cliente
{
    public class ClienteUpdateDto
    {
        public string Nome { get; set; } = string.Empty;
        public ContatoDto Contato { get; set; } = new();
        public EnderecoDto Endereco { get; set; } = new();
    }
}
