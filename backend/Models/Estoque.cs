using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models
{
    [Table("estoque")]
    public class Estoque
    {
        [Key]
        [Column("estoque_id")]
        public int EstoqueId { get; set; }

        [Column("nome_peca")]
        [MaxLength(150)]
        public string NomePeca { get; set; } = string.Empty;

        [Column("codigo_referencia_peca")]
        [MaxLength(100)]
        public string? CodigoReferenciaPeca { get; set; }

        [Column("quantidade_disponivel_peca")]
        public int QuantidadeDisponivelPeca { get; set; }

        [Column("preco_unitario_peca")]
        public decimal? PrecoUnitarioPeca { get; set; }


        [Column("fornecedor_id")]
        public int FornecedorId { get; set; }

        public Fornecedor Fornecedor { get; set; } = null!;
    }
}
