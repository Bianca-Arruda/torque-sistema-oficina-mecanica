using System.ComponentModel.DataAnnotations;
using Backend.Enums;
using Backend.DTOs.Contato;
using Backend.DTOs.Endereco;

namespace Backend.DTOs.Funcionario
{
    public class FuncionarioCreateDto
    {
        [Required]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public string NomeUsuario { get; set; } = string.Empty;

        [Required]
        public string Senha { get; set; } = string.Empty;

        [Required]
        public CargoFuncionario Cargo { get; set; }

        public ContatoDto Contato { get; set; } = new();
        public EnderecoDto Endereco { get; set; } = new();
    }
}
