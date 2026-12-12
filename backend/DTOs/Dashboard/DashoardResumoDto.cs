namespace Backend.DTOs.Dashboard
{
    public class DashboardResumoDto
    {
        public int AgendamentosHoje { get; set; }
        public int AgendamentosConfirmados { get; set; }
        public int AgendamentosPendentes { get; set; }

        public int OrdensEmAndamento { get; set; }

        public int VeiculosEmServico { get; set; }

        public int TotalClientes { get; set; }
    }
}
