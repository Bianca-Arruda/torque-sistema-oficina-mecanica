using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models
{
    [Table("cliente")]
    public class Cliente
    {
        [Key]
        [Column("cliente_id")]
        public int ClienteId { get; set; }

        [Required]
        [Column("nome")]
        [MaxLength(150)]
        public string Nome { get; set; } = string.Empty;


        [Column("contato_id")]
        public int ContatoId { get; set; }
        public Contato Contato { get; set; } = null!;


        [Column("endereco_id")]
        public int EnderecoId { get; set; }
        public Endereco Endereco { get; set; } = null!;
        

        public ICollection<Veiculo> Veiculos { get; set; } = new List<Veiculo>();
        public ICollection<Agendamento> Agendamentos { get; set; } = new List<Agendamento>();
        public ICollection<OrdemServico> OrdemServicos { get; set; } = new List<OrdemServico>();
    }
}
