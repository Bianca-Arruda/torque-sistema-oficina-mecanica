public class UsuarioListDto
{
    public int UsuarioId { get; set; }
    public string NomeUsuario { get; set; } = string.Empty;
    public string Cargo { get; set; } = string.Empty;
    public bool Ativo { get; set; }

    public string Nome { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string? Avatar { get; set; }
}
