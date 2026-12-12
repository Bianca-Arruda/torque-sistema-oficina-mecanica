using System.ComponentModel.DataAnnotations;
using Backend.Enums;

namespace Backend.Models
{
    public class Usuario
    {
        public int UsuarioId { get; set; }

        [Required]
        public string NomeUsuario { get; set; } = string.Empty;

        [Required]
        public string SenhaHash { get; set; } = string.Empty;

        public string? AvatarUrl { get; set; }

        public bool Ativo { get; set; } = true;
        public bool PrimeiroAcesso { get; set; } = true;
        public Funcionario? Funcionario { get; set; }
    }
}
