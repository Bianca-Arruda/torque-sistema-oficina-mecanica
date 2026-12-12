using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Backend.Models.Enums;


namespace Backend.Models
{
    [Table("ordem_servico")]
    public class OrdemServico
    {
        [Key]
        [Column("ordem_servico_id")]
        public int ordemServicoId { get; set; }

        [Column("nome_servico")]
        [MaxLength(150)]
        public string NomeServico { get; set; } = string.Empty;

        [Column("data_abertura_ordem")]
        public DateTime? DataAbertura { get; set; }

        [Column("data_previsao_conclusao_ordem")]
        public DateTime? DataPrevisaoConclusao { get; set; }

        [Column("status_ordem")]
        public StatusOrdem StatusOrdem { get; set; }


        [Column("valor_total_ordem")]
        public decimal ValorTotalOrdem { get; set; }

        [Column("observacao_ordem")]
        public string? Observacao { get; set; }


        [Column("cliente_id")]
        public int ClienteId { get; set; }

        public Cliente Cliente { get; set; } = null!;


        [Column("veiculo_id")]
        public int VeiculoId { get; set; }

        public Veiculo Veiculo { get; set; } = null!;

        [Column("funcionario_id")]
        public int FuncionarioId { get; set; }

        public Funcionario Funcionario { get; set; } = null!;

    }
}
