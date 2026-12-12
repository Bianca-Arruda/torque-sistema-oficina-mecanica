using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Backend.Enums;

namespace Backend.Models
{
    [Table("endereco")]
    public class Endereco
    {
        [Key]
        [Column("endereco_id")]
        public int EnderecoId { get; set; }

        [Column("rua")]
        [MaxLength(150)]
        public string? Rua { get; set; }

        [Column("numero")]
        public int? Numero { get; set; }

        [Column("bairro")]
        [MaxLength(100)]
        public string? Bairro { get; set; }

        [Column("cidade")]
        [MaxLength(100)]
        public string? Cidade { get; set; }

        [Column("estado")]
        public Estado? Estado { get; set; }

        [Column("cep")]
        [MaxLength(10)]
        public string? Cep { get; set; }


        public Cliente? Cliente { get; set; }
    }
}
