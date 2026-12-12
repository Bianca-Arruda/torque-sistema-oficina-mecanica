using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models
{
    [Table("fornecedor")]
    public class Fornecedor
    {
        [Key]
        [Column("fornecedor_id")]
        public int FornecedorId { get; set; }

        [Required]
        [Column("razao_social")]
        [MaxLength(150)]
        public string RazaoSocial { get; set; } = string.Empty;

        [Column("nome_fantasia")]
        [MaxLength(150)]
        public string NomeFantasia { get; set; } = string.Empty;

        [Column("contato_id")]
        public int ContatoId { get; set; }
        public Contato Contato { get; set; } = null!;

        [Column("endereco_id")]
        public int EnderecoId { get; set; }
        public Endereco Endereco { get; set; } = null!;

        public ICollection<Estoque> Estoques { get; set; } = new List<Estoque>();
    }
}
