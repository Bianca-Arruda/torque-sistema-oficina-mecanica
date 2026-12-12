namespace Backend.DTOs.Pagamento
{
    public class PagamentoResponseDto
    {
        public string InvoiceUrl { get; set; } = string.Empty;

        public string PixQrCode { get; set; } = string.Empty;

        public string PixCopiaCola { get; set; } = string.Empty;
    }
}