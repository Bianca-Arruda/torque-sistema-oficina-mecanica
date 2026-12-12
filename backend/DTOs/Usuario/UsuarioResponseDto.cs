using Backend.Enums;

namespace Backend.DTOs.Usuario
{
    public class UsuarioResponseDto
    {
        public int UsuarioId { get; set; }
        public string NomeUsuario { get; set; } = string.Empty;
        public CargoFuncionario Cargo { get; set; }
        public bool Ativo { get; set; }
    }
}
