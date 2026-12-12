using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Backend.Enums;
using Backend.DTOs.Auth;

namespace Backend.Models
{
    [Table("funcionario")]
    public class Funcionario
    {
        public int FuncionarioId { get; set; }

        public string Nome { get; set; } = string.Empty;

        public int? UsuarioId { get; set; }

        public Usuario? Usuario { get; set; }
        
        public CargoFuncionario Cargo { get; set; }

        [Column("contato_id")]
        public int ContatoId { get; set; }
        public Contato Contato { get; set; } = null!;

        [Column("endereco_id")]
        public int? EnderecoId { get; set; }
        public Endereco? Endereco { get; set; } = null!;

        public bool NotificacaoAgendamento { get; set; }

        public bool NotificacaoOrdemServico { get; set; }

        public bool NotificacaoEstoqueBaixo { get; set; }

        public bool NotificacaoWhatsapp { get; set; }

        public ICollection<OrdemServico> OrdemServicos { get; set; } = new List<OrdemServico>();
    }
}
