using Backend.Enums;

namespace Backend.DTOs.Endereco
{
    public class EnderecoDto
    {
        public string? Rua { get; set; }
        public int? Numero { get; set; }
        public string? Bairro { get; set; }
        public string? Cidade { get; set; }
        public Estado? Estado { get; set; }
        public string? Cep { get; set; }
    }
}
