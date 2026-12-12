using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.Models;
using Backend.DTOs.Estoque;
using Backend.Services.Interfaces;

namespace Backend.Services
{
    public class EstoqueService : IEstoqueService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        private readonly NotificacaoService _notificacaoService;

        public EstoqueService(AppDbContext context, IMapper mapper, NotificacaoService notificacaoService)
        {
            _context = context;
            _mapper = mapper;
            _notificacaoService = notificacaoService;
        }

        public async Task<IEnumerable<EstoqueResponseDto>> GetAllAsync()
        {
            var estoque = await _context.Estoques
                .Include(e => e.Fornecedor)
                .ToListAsync();

            return _mapper.Map<IEnumerable<EstoqueResponseDto>>(estoque);
        }

        public async Task<EstoqueResponseDto?> GetByIdAsync(int id)
        {
            var estoque = await _context.Estoques
                .Include(e => e.Fornecedor)
                .FirstOrDefaultAsync(e => e.EstoqueId == id);

            if (estoque == null) return null;

            return _mapper.Map<EstoqueResponseDto>(estoque);
        }

        public async Task<EstoqueResponseDto> CreateAsync(EstoqueCreateDto dto)
        {
            var estoque = _mapper.Map<Estoque>(dto);

            _context.Estoques.Add(estoque);
            await _context.SaveChangesAsync();

            await _context.Entry(estoque)
                .Reference(e => e.Fornecedor)
                .LoadAsync();

            return _mapper.Map<EstoqueResponseDto>(estoque);
        }

        public async Task<bool> UpdateAsync(int id, EstoqueUpdateDto dto)
        {
            var estoque = await _context.Estoques.FindAsync(id);

            if (estoque == null) return false;

            var quantidadeAnterior = estoque.QuantidadeDisponivelPeca;

            _mapper.Map(dto, estoque);

            await _context.SaveChangesAsync();

            var config = await _context.Set<Configuracao>().FirstOrDefaultAsync();

            if (
    config != null &&
    quantidadeAnterior > config.EstoqueMinimo &&
    estoque.QuantidadeDisponivelPeca <= config.EstoqueMinimo
)
            {
                string mensagem;

if (estoque.QuantidadeDisponivelPeca <= config.EstoqueCritico)
{
    mensagem =
        $"🚨 ESTOQUE CRÍTICO\n\n" +
        $"Peça: {estoque.NomePeca}\n" +
        $"Quantidade: {estoque.QuantidadeDisponivelPeca}";
}
else
{
    mensagem =
        $"⚠️ Estoque baixo\n\n" +
        $"Peça: {estoque.NomePeca}\n" +
        $"Quantidade: {estoque.QuantidadeDisponivelPeca}";
}

               await _notificacaoService.NotificarEstoque(mensagem);
            }
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var estoque = await _context.Estoques.FindAsync(id);

            if (estoque == null) return false;

            _context.Estoques.Remove(estoque);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
