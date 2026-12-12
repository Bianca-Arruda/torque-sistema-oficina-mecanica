using Backend.Data;
using Backend.DTOs.Configuracao;
using Backend.Models;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{
    public class ConfiguracaoService : IConfiguracaoService
    {
        private readonly AppDbContext _context;

        public ConfiguracaoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ConfiguracaoDto> GetAsync()
        {
            var config = await _context.Set<Configuracao>().FirstOrDefaultAsync();

            if (config == null)
            {
                config = new Configuracao();
                _context.Add(config);
                await _context.SaveChangesAsync();
            }

            return new ConfiguracaoDto
            {
                EstoqueMinimo = config.EstoqueMinimo,
                EstoqueReposicao = config.EstoqueReposicao,
                EstoqueCritico = config.EstoqueCritico,
                NotificacaoAgendamento = config.NotificacaoAgendamento,
                NotificacaoOrdemServico = config.NotificacaoOrdemServico,
                NotificacaoEstoqueBaixo = config.NotificacaoEstoqueBaixo,
                NotificacaoWhatsapp = config.NotificacaoWhatsapp
            };
        }

        public async Task UpdateAsync(ConfiguracaoDto dto)
        {
            var config = await _context.Set<Configuracao>().FirstOrDefaultAsync();

            if (config == null)
            {
                config = new Configuracao();
                _context.Add(config);
            }

            config.EstoqueMinimo = dto.EstoqueMinimo;
            config.EstoqueReposicao = dto.EstoqueReposicao;
            config.EstoqueCritico = dto.EstoqueCritico;

            config.NotificacaoAgendamento = dto.NotificacaoAgendamento;
            config.NotificacaoOrdemServico = dto.NotificacaoOrdemServico;
            config.NotificacaoEstoqueBaixo = dto.NotificacaoEstoqueBaixo;
            config.NotificacaoWhatsapp = dto.NotificacaoWhatsapp;

            await _context.SaveChangesAsync();
        }
    }
}