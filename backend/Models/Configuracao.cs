namespace Backend.Models
{
    public class Configuracao
    {
        public int Id { get; set; }

        public int EstoqueMinimo { get; set; }
        public int EstoqueReposicao { get; set; }
        public int EstoqueCritico { get; set; }

        public bool NotificacaoAgendamento { get; set; }
        public bool NotificacaoOrdemServico { get; set; }
        public bool NotificacaoEstoqueBaixo { get; set; }
        public bool NotificacaoWhatsapp { get; set; }
    }
}