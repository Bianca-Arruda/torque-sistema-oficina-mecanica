using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Backend.Enums;

namespace Backend.Models
{
    [Table("agendamento")]
    public class Agendamento
    {
        [Key]
        [Column("agendamento_id")]
        public int AgendamentoId { get; set; }

        [Column("servico_desejado")]
        [MaxLength(150)]
        public string ServicoDesejado { get; set; } = string.Empty;

        [Column("data_hora_agendamento")]
        public DateTime DataHoraAgendamento { get; set; }

        [Column("status_agendamento")]
        [MaxLength(50)]
        public StatusAgendamento StatusAgendamento { get; set; }

        [Column("cliente_id")]
        public int ClienteId { get; set; }

        public Cliente Cliente { get; set; } = null!;


        [Column("veiculo_id")]
        public int VeiculoId { get; set; }
        public Veiculo Veiculo { get; set; } = null!;

    }
}
