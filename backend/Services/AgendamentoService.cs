using AutoMapper;
using Backend.Data;
using Backend.DTOs.Agendamento;
using Backend.Models;
using Backend.Enums;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{
    
    public class AgendamentoService : IAgendamentoService
    {
        private readonly AppDbContext _context;

        private readonly NotificacaoService _notificacaoService;
        private readonly IMapper _mapper;

        private string MontarMensagemStatus(Agendamento agendamento)
{
    return agendamento.StatusAgendamento switch
    {
        Enums.StatusAgendamento.Pendente =>
            $"🔧 Seu agendamento está PENDENTE.",

        Enums.StatusAgendamento.Confirmado =>
            $"✅ Agendamento CONFIRMADO!\nAguardamos você em {agendamento.DataHoraAgendamento:dd/MM HH:mm}",

        Enums.StatusAgendamento.Concluido =>
            $"🚗 VEÍCULO ENTREGUE NA OFICINA\nO veículo foi encaminahdo para Ordem de Serviço.",

        Enums.StatusAgendamento.Cancelado =>
            $"❌ Seu agendamento foi CANCELADO!",

        _ => "Atualização no seu agendamento."
    };
}

        public AgendamentoService(AppDbContext context, IMapper mapper, NotificacaoService notificacaoService)
        {
            _context = context;
            _mapper = mapper;
            _notificacaoService = notificacaoService;
        }

        public async Task<IEnumerable<AgendamentoResponseDto>> GetAllAsync()
        {
            var agendamentos = await _context.Agendamentos
                .Include(a => a.Cliente)
                .Include(a => a.Veiculo)
                .ToListAsync();

            return _mapper.Map<IEnumerable<AgendamentoResponseDto>>(agendamentos);
        }

        public async Task<AgendamentoResponseDto?> GetByIdAsync(int id)
        {
            var agendamento = await _context.Agendamentos
                .Include(a => a.Cliente)
                .Include(a => a.Veiculo)
                .FirstOrDefaultAsync(a => a.AgendamentoId == id);

            if (agendamento == null)
                return null;

            return _mapper.Map<AgendamentoResponseDto>(agendamento);
        }

        public async Task<AgendamentoResponseDto> CreateAsync(AgendamentoCreateDto dto)
{
    var agendamento = _mapper.Map<Agendamento>(dto);

    _context.Agendamentos.Add(agendamento);
    await _context.SaveChangesAsync();

    await _context.Entry(agendamento)
        .Reference(a => a.Cliente)
        .Query()
        .Include(c => c.Contato)
        .LoadAsync();

    await _context.Entry(agendamento)
        .Reference(a => a.Veiculo)
        .LoadAsync();

    var telefoneCliente = agendamento.Cliente?.Contato?.Telefone;

    if (!string.IsNullOrWhiteSpace(telefoneCliente))
    {
        var mensagem =
            $"🔔 Agendamento criado para {agendamento.DataHoraAgendamento:dd/MM HH:mm}";

        await _notificacaoService.NotificarClienteAgendamento(
            telefoneCliente,
            mensagem
        );
    }

    return _mapper.Map<AgendamentoResponseDto>(agendamento);
}
/*
        public async Task<bool> UpdateAsync(int id, AgendamentoUpdateDto dto)
        {
            var agendamento = await _context.Agendamentos.FindAsync(id);
            if (agendamento == null)
                return false;

            _mapper.Map(dto, agendamento);

            await _context.SaveChangesAsync();
            return true;
        }*/

        public async Task<bool> UpdateAsync(int id, AgendamentoUpdateDto dto)
{
    var agendamento = await _context.Agendamentos
        .Include(a => a.Cliente)
            .ThenInclude(c => c.Contato)
        .Include(a => a.Veiculo)
        .FirstOrDefaultAsync(a => a.AgendamentoId == id);

    if (agendamento == null)
        return false;

    var statusAnterior = agendamento.StatusAgendamento;

    _mapper.Map(dto, agendamento);

    agendamento.ServicoDesejado = dto.ServicoDesejado;
agendamento.DataHoraAgendamento = dto.DataHoraAgendamento;
agendamento.StatusAgendamento = Enum.Parse<StatusAgendamento>(dto.StatusAgendamento);
agendamento.ClienteId = dto.ClienteId;
agendamento.VeiculoId = dto.VeiculoId;

    await _context.SaveChangesAsync();

    if (statusAnterior != agendamento.StatusAgendamento)
    {
        var telefone = agendamento.Cliente?.Contato?.Telefone;

        if (!string.IsNullOrWhiteSpace(telefone))
        {
            var mensagem = MontarMensagemStatus(agendamento);

            await _notificacaoService.NotificarClienteAgendamento(
    telefone,
    mensagem
);        
        }
       
    }

    return true;
}


        public async Task<bool> DeleteAsync(int id)
        {
            var agendamento = await _context.Agendamentos.FindAsync(id);
            if (agendamento == null)
                return false;

            _context.Agendamentos.Remove(agendamento);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
