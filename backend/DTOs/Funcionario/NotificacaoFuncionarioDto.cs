namespace Backend.DTOs.Funcionario
{
    public class NotificacaoFuncionarioDto
    {
        public bool NotificacaoAgendamento { get; set; }

        public bool NotificacaoOrdemServico { get; set; }

        public bool NotificacaoEstoqueBaixo { get; set; }

        public bool NotificacaoWhatsapp { get; set; }
    }
}