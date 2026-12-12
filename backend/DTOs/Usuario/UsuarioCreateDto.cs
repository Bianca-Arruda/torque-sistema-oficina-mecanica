using Backend.Enums;
using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs.Usuario
{
    public class UsuarioCreateDto
    {

        public string Nome { get; set; } = string.Empty;

        [Required]
        public string NomeUsuario { get; set; } = string.Empty;

        
        public string? Senha { get; set; } = string.Empty;

        [Required]
        public CargoFuncionario Cargo { get; set; }

        public string? Telefone { get; set; }
        
    }
}
