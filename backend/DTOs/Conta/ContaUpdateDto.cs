namespace Backend.DTOs.Conta
{
    public class ContaUpdateDto
    {
        public string Nome { get; set; } = string.Empty;
        public string? Telefone { get; set; }
    }
}