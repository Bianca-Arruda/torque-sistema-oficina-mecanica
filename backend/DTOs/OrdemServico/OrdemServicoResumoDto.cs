namespace Backend.DTOs.OrdemServico
{
    public class OrdemServicoResumoDto
    {
        public DateTime? DataAbertura { get; set; }

        public DateTime? DataPrevisaoConclusao { get; set; }

        public string StatusOrdem { get; set; } = string.Empty;

        public decimal ValorTotalOrdem { get; set; }
    }
}
