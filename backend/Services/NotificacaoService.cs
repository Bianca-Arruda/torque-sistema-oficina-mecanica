using Backend.Data;
using Backend.Models;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{
    public class NotificacaoService
    {
        private readonly AppDbContext _context;
        private readonly IWhatsappService _whatsapp;

        public NotificacaoService(AppDbContext context, IWhatsappService whatsapp)
        {
            _context = context;
            _whatsapp = whatsapp;
        }

        public async Task NotificarUsuarioCriado(string telefone, string mensagem)
        {
            var config = await _context.Set<Configuracao>().FirstOrDefaultAsync();
            Console.WriteLine($"CONFIG NULL? {config == null}");
            
            if (config != null)
    {
        Console.WriteLine($"WHATSAPP ATIVO? {config.NotificacaoWhatsapp}");
    }

            if (config == null) return;

            if (config.NotificacaoWhatsapp)
            {
                Console.WriteLine("ENVIANDO WHATSAPP...");
                await _whatsapp.EnviarMensagemAsync(telefone, mensagem);
            }
            
        }
/*
        public async Task NotificarAgendamento(string telefone, string mensagem)
        {
            var config = await _context.Set<Configuracao>().FirstOrDefaultAsync();

            if (config == null) return;

            if (config.NotificacaoAgendamento && config.NotificacaoWhatsapp)
            {
                await _whatsapp.EnviarMensagemAsync(telefone, mensagem);
            }
        }*/

        public async Task NotificarOrdemServico(string telefone, string mensagem)
        {
            var config = await _context.Set<Configuracao>().FirstOrDefaultAsync();

            if (config == null) return;

            if (config.NotificacaoOrdemServico && config.NotificacaoWhatsapp)
            {
                await _whatsapp.EnviarMensagemAsync(telefone, mensagem);
            }
        }

       public async Task NotificarEstoque(string mensagem)
{
    var config = await _context.Set<Configuracao>()
        .FirstOrDefaultAsync();

    if (config == null)
        return;

    if (
        !config.NotificacaoEstoqueBaixo ||
        !config.NotificacaoWhatsapp
    )
        return;

    var funcionarios = await _context.Funcionarios
        .Include(f => f.Contato)
        .Where(f =>
            f.NotificacaoEstoqueBaixo &&
            f.NotificacaoWhatsapp)
        .ToListAsync();

    foreach (var funcionario in funcionarios)
    {
        if (!string.IsNullOrWhiteSpace(funcionario.Contato?.Telefone))
        {
            await _whatsapp.EnviarMensagemAsync(
                funcionario.Contato.Telefone,
                mensagem
            );
        }
    }
}

public async Task NotificarFuncionariosAgendamento(string mensagem)
{
    var config = await _context.Set<Configuracao>()
        .FirstOrDefaultAsync();

    if (config == null)
        return;

    if (
        !config.NotificacaoAgendamento ||
        !config.NotificacaoWhatsapp
    )
        return;

    var funcionarios = await _context.Funcionarios
        .Include(f => f.Contato)
        .Where(f =>
            f.NotificacaoAgendamento &&
            f.NotificacaoWhatsapp)
        .ToListAsync();

    foreach (var funcionario in funcionarios)
    {
        if (!string.IsNullOrWhiteSpace(funcionario.Contato?.Telefone))
        {
            await _whatsapp.EnviarMensagemAsync(
                funcionario.Contato.Telefone,
                mensagem
            );
        }
    }
}
public async Task NotificarFuncionariosOS(string mensagem)
{
    var config = await _context.Set<Configuracao>()
        .FirstOrDefaultAsync();

    if (config == null)
        return;

    if (
        !config.NotificacaoOrdemServico ||
        !config.NotificacaoWhatsapp
    )
        return;

    var funcionarios = await _context.Funcionarios
        .Include(f => f.Contato)
        .Where(f =>
            f.NotificacaoOrdemServico &&
            f.NotificacaoWhatsapp)
        .ToListAsync();

    foreach (var funcionario in funcionarios)
    {
        if (!string.IsNullOrWhiteSpace(funcionario.Contato?.Telefone))
        {
            await _whatsapp.EnviarMensagemAsync(
                funcionario.Contato.Telefone,
                mensagem
            );
        }
    }
}

public async Task NotificarClienteAgendamento(
    string telefone,
    string mensagem)
{
    var config = await _context.Set<Configuracao>()
        .FirstOrDefaultAsync();

    if (config == null)
        return;

    if (
        config.NotificacaoAgendamento &&
        config.NotificacaoWhatsapp
    )
    {
        await _whatsapp.EnviarMensagemAsync(
            telefone,
            mensagem
        );
    }
}

public async Task NotificarClienteOS(
    string telefone,
    string mensagem)
{
    var config = await _context.Set<Configuracao>()
        .FirstOrDefaultAsync();

    if (config == null)
        return;

    if (
        config.NotificacaoOrdemServico &&
        config.NotificacaoWhatsapp
    )
    {
        await _whatsapp.EnviarMensagemAsync(
            telefone,
            mensagem
        );
    }
}

    }
}