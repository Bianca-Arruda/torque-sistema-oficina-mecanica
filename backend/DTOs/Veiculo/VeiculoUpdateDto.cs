namespace Backend.DTOs.Veiculo
{
    public class VeiculoUpdateDto
    {
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int AnoVeiculo { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string TipoVeiculo { get; set; } = string.Empty;
        public int ClienteId { get; set; }
    }
}
