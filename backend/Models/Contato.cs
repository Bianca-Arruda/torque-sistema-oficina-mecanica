using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models
{
    [Table("contato")]
    public class Contato
    {
        [Key]
        [Column("contato_id")]
        public int ContatoId { get; set; }

        [Column("telefone")]
        [MaxLength(20)]
        public string? Telefone { get; set; }

        [Column("email")]
        [MaxLength(150)]
        public string? Email { get; set; }

        [Column("cpf")]
        [MaxLength(14)]
        public string? Cpf { get; set; }

        [Column("rg")]
        [MaxLength(20)]
        public string? Rg { get; set; }

        [Column("cnpj")]
        [MaxLength(20)]
        public string? Cnpj { get; set; }


        public Cliente? Cliente { get; set; }

        public Funcionario? Funcionario { get; set; }
    }
}
