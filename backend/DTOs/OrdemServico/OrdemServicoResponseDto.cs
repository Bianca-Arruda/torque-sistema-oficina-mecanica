using Backend.Models.Enums;
using Backend.DTOs.Cliente;
using Backend.DTOs.Funcionario;
using Backend.DTOs.Veiculo;

namespace Backend.DTOs.OrdemServico
{
    public class OrdemServicoResponseDto
    {
        public int ordemServicoId { get; set; }

        public string NomeServico { get; set; } = string.Empty;
        public DateTime? DataAbertura { get; set; }

        public DateTime? DataPrevisaoConclusao { get; set; }

        public StatusOrdem StatusOrdem { get; set; }

        public decimal ValorTotalOrdem { get; set; }

        public string? Observacao { get; set; }

        public ClienteResumoDto Cliente { get; set; } = new();

        public FuncionarioResumoDto Funcionario { get; set; } = new();

        public VeiculoResumoDto Veiculo { get; set; } = new();
    }
}
