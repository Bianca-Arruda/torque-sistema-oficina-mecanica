using System.ComponentModel.DataAnnotations;
using Backend.Enums;
using Backend.DTOs.Contato;
using Backend.DTOs.Endereco;

namespace Backend.DTOs.Funcionario
{
    public class FuncionarioUpdateDto
    {
        [Required]
        public string? Nome { get; set; } = string.Empty;

        [Required]
        public CargoFuncionario Cargo { get; set; }

        [Required]
        public ContatoDto Contato { get; set; } = new();

        [Required]
        public EnderecoDto Endereco { get; set; } = new();
    }
}
