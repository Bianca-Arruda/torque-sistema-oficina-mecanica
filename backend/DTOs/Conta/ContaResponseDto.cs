namespace Backend.DTOs.Conta
{
    public class ContaResponseDto
    {
        public string Nome { get; set; } = string.Empty;
        public string NomeUsuario { get; set; } = string.Empty;
        public string Cargo { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;

        public string? Avatar { get; set; }
    }
}