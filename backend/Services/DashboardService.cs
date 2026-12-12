using Backend.Data;
using Backend.DTOs.Dashboard;
using Microsoft.EntityFrameworkCore;
using Backend.Models.Enums;
using Backend.Models;

namespace Backend.Services
{
    public class DashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardDto> ObterDashboardAsync()
        {
            var hoje = DateTime.UtcNow.Date;
            

            var inicioHoje = hoje;
            var fimHoje = hoje.AddDays(1);

            var seteDiasAtras = hoje.AddDays(-6);


            var resumo = new DashboardResumoDto
            {
                AgendamentosHoje = await _context.Agendamentos
                    .Where(a => a.DataHoraAgendamento >= inicioHoje 
                            && a.DataHoraAgendamento < fimHoje)
                    .CountAsync(),

                AgendamentosConfirmados = await _context.Agendamentos
                    .Where(a => a.StatusAgendamento == Enums.StatusAgendamento.Confirmado
                            && a.DataHoraAgendamento >= inicioHoje
                            && a.DataHoraAgendamento < fimHoje)
                    .CountAsync(),

                AgendamentosPendentes = await _context.Agendamentos
                    .Where(a => a.StatusAgendamento == Enums.StatusAgendamento.Pendente
                            && a.DataHoraAgendamento >= inicioHoje
                            && a.DataHoraAgendamento < fimHoje)
                    .CountAsync(),


                OrdensEmAndamento = await _context.OrdemServicos
                    .Where(o => o.StatusOrdem == StatusOrdem.Pendente)
                    .CountAsync(),

                VeiculosEmServico = await _context.OrdemServicos
                    .Where(o => o.StatusOrdem == StatusOrdem.Pendente)
                    .Select(o => o.VeiculoId)
                    .Distinct()
                    .CountAsync(),

                TotalClientes = await _context.Clientes.CountAsync()
            };

            var agendamentos = await _context.Agendamentos
                .Where(a => a.DataHoraAgendamento >= seteDiasAtras)
                .GroupBy(a => a.DataHoraAgendamento.Date)
                .Select(g => new AgendamentoChartDto
                {
                    Date = g.Key,
                    Agendados = g.Count(),
                    Concluidos = g.Count(x => x.StatusAgendamento == Enums.StatusAgendamento.Concluido)
                })
                .OrderBy(x => x.Date)
                .ToListAsync();

            var ordensStatus = await _context.OrdemServicos
                .GroupBy(o => o.StatusOrdem)
                .Select(g => new OrdensStatusDto
                {
                    Status = g.Key.ToString(),
                    Total = g.Count()
                })
                .ToListAsync();

            var proximosAgendamentos = await _context.Agendamentos
                .Include(a => a.Cliente)
                .Include(a => a.Veiculo)
                .Where(a => a.DataHoraAgendamento >= DateTime.UtcNow)
                .OrderBy(a => a.DataHoraAgendamento)
                .Take(5)
                .Select(a => new ProximoAgendamentoDto
                {
                    Horario = a.DataHoraAgendamento.ToString("HH:mm"),
                    Cliente = a.Cliente.Nome,
                    Veiculo = a.Veiculo.Modelo,
                    Servico = a.ServicoDesejado,
                    Mecanico = "" 
                })
                .ToListAsync();

            var config = await _context.Set<Configuracao>().FirstOrDefaultAsync();

            if (config == null)
            {
                config = new Configuracao
                {
                    EstoqueMinimo = 10,
                    EstoqueCritico = 5
                };
            }
            var estoqueAlertas = await _context.Estoques
                .Where(e => e.QuantidadeDisponivelPeca <= config.EstoqueMinimo)
                .Select(e => new EstoqueAlertaDto
                {
                    Item = e.NomePeca,
                    Atual = e.QuantidadeDisponivelPeca,
                    Minimo = config.EstoqueMinimo,
                    Nivel = e.QuantidadeDisponivelPeca <= config.EstoqueCritico 
                        ? "Crítico" 
                        : "Baixo"
                })
                .ToListAsync();

            return new DashboardDto
            {
                Resumo = resumo,
                Agendamentos = agendamentos,
                OrdensStatus = ordensStatus,
                ProximosAgendamentos = proximosAgendamentos,
                EstoqueAlertas = estoqueAlertas
            };
        }
    }
}
