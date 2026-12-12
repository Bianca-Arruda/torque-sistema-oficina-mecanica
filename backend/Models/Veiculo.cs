using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Backend.Enums;

namespace Backend.Models
{
    [Table("veiculo")]
    public class Veiculo
    {
        [Key]
        [Column("veiculo_id")]
        public int VeiculoId { get; set; }

        [Required]
        [Column("marca")]
        [MaxLength(100)]
        public string Marca { get; set; } = string.Empty;

        [Required]
        [Column("modelo")]
        [MaxLength(100)]
        public string Modelo { get; set; } = string.Empty;

        [Required]
        [Column("ano")]
        public int Ano { get; set; }

        [Required]
        [Column("placa")]
        [MaxLength(10)]
        public string Placa { get; set; } = string.Empty;

        [Required]
        [Column("tipo_veiculo")]
        public TipoVeiculo TipoVeiculo { get; set; }

        [Column("cliente_id")]
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;
        public ICollection<Agendamento> Agendamentos { get; set; } = new List<Agendamento>();
        public ICollection<OrdemServico> OrdemServicos { get; set; } = new List<OrdemServico>();
    }
}
