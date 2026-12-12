using AutoMapper;
using Backend.Data;
using Backend.DTOs.OrdemServico;
using Backend.Models;
using Backend.Models.Enums;
using Backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace Backend.Services
{
    public class OrdemServicoService : IOrdemServicoService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        private readonly NotificacaoService _notificacaoService;

        public OrdemServicoService(AppDbContext context, IMapper mapper, NotificacaoService notificacaoService)
        {
            _context = context;
            _mapper = mapper;
            _notificacaoService = notificacaoService;
        }

       private string MontarMensagemCliente(OrdemServico ordem)
{
    return ordem.StatusOrdem switch
    {
        StatusOrdem.Pendente =>
            $"🔧 Sua OS está PENDENTE.\nServiço: {ordem.NomeServico}",

        StatusOrdem.Confirmado =>
            $"✅ OS CONFIRMADA\n" +
            $"Serviço: {ordem.NomeServico}\n" +
            $"Mecânico: {ordem.Funcionario?.Nome}\n" +
            $"Valor: R$ {ordem.ValorTotalOrdem}",

        StatusOrdem.Concluido =>
            $"🚗 OS CONCLUÍDA\n" +
            $"Serviço: {ordem.NomeServico}\n" +
            $"Você já pode retirar seu veículo na oficina.",

        StatusOrdem.Cancelado =>
            $"❌ OS CANCELADA\nServiço: {ordem.NomeServico}",

        _ => "Atualização na sua ordem de serviço."
    };
}

private string MontarMensagemFuncionario(OrdemServico ordem)
{
    return
        $"🛠 NOVA/ATUALIZAÇÃO OS #{ordem.ordemServicoId}\n" +
        $"Serviço: {ordem.NomeServico}\n" +
        $"Cliente: {ordem.Cliente?.Nome}\n" +
        $"Status: {ordem.StatusOrdem}\n" +
        $"Valor: R$ {ordem.ValorTotalOrdem}";
}

        public async Task<bool> TemPagamentoAsync(int ordemServicoId)
{
    return await _context.Pagamentos
        .AnyAsync(p => p.OrdemServicoId == ordemServicoId);
}

        public async Task<IEnumerable<OrdemServicoResponseDto>> GetAllAsync()
        {
            var ordens = await _context.OrdemServicos
                .Include(o => o.Cliente)
                .Include(o => o.Veiculo)
                .Include(o => o.Funcionario)
                    .ThenInclude(f => f.Usuario)
                .ToListAsync();

            return _mapper.Map<IEnumerable<OrdemServicoResponseDto>>(ordens);
        }

        public async Task<OrdemServicoResponseDto?> GetByIdAsync(int id)
        {
            var ordem = await _context.OrdemServicos
                .Include(o => o.Cliente)
                .Include(o => o.Veiculo)
                .Include(o => o.Funcionario)
                    .ThenInclude(f => f.Usuario)
                .FirstOrDefaultAsync(o => o.ordemServicoId == id);

            if (ordem == null)
                return null;

            return _mapper.Map<OrdemServicoResponseDto>(ordem);
        }

        public async Task<OrdemServicoResponseDto> CreateAsync(OrdemServicoCreateDto dto)
        {
            var ordem = _mapper.Map<OrdemServico>(dto);

            ordem.ValorTotalOrdem = dto.ValorTotalOrdem;

            _context.OrdemServicos.Add(ordem);
           await _context.SaveChangesAsync();

// carregar dependências ANTES de usar
await _context.Entry(ordem)
    .Reference(o => o.Cliente)
    .Query()
    .Include(c => c.Contato)
    .LoadAsync();

await _context.Entry(ordem)
    .Reference(o => o.Funcionario)
    .Query()
    .Include(f => f.Contato)
    .LoadAsync();

await _context.Entry(ordem)
    .Reference(o => o.Veiculo)
    .LoadAsync();

var clienteTelefone = ordem.Cliente?.Contato?.Telefone;
var funcionarioTelefone = ordem.Funcionario?.Contato?.Telefone;

var mensagemCliente = MontarMensagemCliente(ordem);
var mensagemFuncionario = MontarMensagemFuncionario(ordem);

if (!string.IsNullOrWhiteSpace(clienteTelefone))
{
    await _notificacaoService.NotificarClienteOS(
        clienteTelefone,
        mensagemCliente
    );
}

if (!string.IsNullOrWhiteSpace(funcionarioTelefone))
{
    await _notificacaoService.NotificarOrdemServico(
        funcionarioTelefone,
        mensagemFuncionario
    );
}

            return _mapper.Map<OrdemServicoResponseDto>(ordem);
        }

        //public async Task<bool> UpdateAsync(int id, OrdemServicoUpdateDto dto)
public async Task<OrdemServicoResponseDto?> UpdateAsync(
    int id,
    OrdemServicoUpdateDto dto)
{
    var ordem = await _context.OrdemServicos
        .Include(o => o.Cliente)
            .ThenInclude(c => c.Contato)
        .Include(o => o.Funcionario)
    .ThenInclude(f => f.Contato)
        .FirstOrDefaultAsync(o => o.ordemServicoId == id);

    if (ordem == null)
        return null;

    var statusAnterior = ordem.StatusOrdem;

    // validações
    var clienteExiste = await _context.Clientes
        .AnyAsync(c => c.ClienteId == dto.ClienteId);

    if (!clienteExiste)
        return null;

    var veiculoExiste = await _context.Veiculos
        .AnyAsync(v => v.VeiculoId == dto.VeiculoId);

    if (!veiculoExiste)
        return null;

    var funcionarioExiste = await _context.Funcionarios
        .AnyAsync(f => f.FuncionarioId == dto.FuncionarioId);

    if (!funcionarioExiste)
        return null;

    var temPagamento = await _context.Pagamentos
        .AnyAsync(p => p.OrdemServicoId == id);

    if (temPagamento)
        return null;

    ordem.NomeServico = dto.NomeServico;
    ordem.DataAbertura = dto.DataAbertura;
    ordem.DataPrevisaoConclusao = dto.DataPrevisaoConclusao;
    ordem.StatusOrdem = dto.StatusOrdem;
    ordem.ValorTotalOrdem = dto.ValorTotalOrdem;
    ordem.Observacao = dto.Observacao;
    ordem.ClienteId = dto.ClienteId;
    ordem.VeiculoId = dto.VeiculoId;
    ordem.FuncionarioId = dto.FuncionarioId;

    await _context.SaveChangesAsync();

    if (statusAnterior != ordem.StatusOrdem)
{
    var mensagemCliente = MontarMensagemCliente(ordem);
    var mensagemFuncionario = MontarMensagemFuncionario(ordem);

    var telefoneCliente = ordem.Cliente?.Contato?.Telefone;

    // CLIENTE
    if (!string.IsNullOrWhiteSpace(telefoneCliente))
    {
        await _notificacaoService.NotificarClienteOS(
            telefoneCliente,
            mensagemCliente
        );
    }

    // FUNCIONÁRIOS (sempre que status mudar)
    await _notificacaoService.NotificarFuncionariosOS(
        mensagemFuncionario
    );
}

    await _context.Entry(ordem)
        .Reference(o => o.Veiculo)
        .LoadAsync();

    await _context.Entry(ordem)
        .Reference(o => o.Funcionario)
        .LoadAsync();

    return _mapper.Map<OrdemServicoResponseDto>(ordem);
}

        public async Task<bool> DeleteAsync(int id)
        {
            var ordem = await _context.OrdemServicos
                .FirstOrDefaultAsync(o => o.ordemServicoId == id);

            if (ordem == null)
                return false;

            _context.OrdemServicos.Remove(ordem);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
