public class LoginResponseDto
{
    public int Id { get; set; }
    public string? Nome { get; set; }
    public string? Cargo { get; set; }
    public string? Token { get; set; }
    public bool PrimeiroAcesso { get; set; }
}