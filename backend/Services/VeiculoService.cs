using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.DTOs.Veiculo;
using Backend.Enums;
using Backend.Models;
using Backend.Services.Interfaces;

namespace Backend.Services
{
    public class VeiculoService : IVeiculoService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public VeiculoService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<VeiculoResponseDto>> GetAllAsync()
        {
            var veiculos = await _context.Veiculos
                .Include(v => v.Cliente)
                .Include(v => v.Agendamentos)
                .Include(v => v.OrdemServicos)
                .ToListAsync();

            return _mapper.Map<List<VeiculoResponseDto>>(veiculos);
        }

        public async Task<VeiculoResponseDto?> GetByIdAsync(int id)
        {
            var veiculo = await _context.Veiculos
                .Include(v => v.Cliente)
                .Include(v => v.Agendamentos)
                .Include(v => v.OrdemServicos)
                .FirstOrDefaultAsync(v => v.VeiculoId == id);

            if (veiculo == null)
                return null;

            return _mapper.Map<VeiculoResponseDto>(veiculo);
        }

        public async Task<VeiculoResponseDto> CreateAsync(VeiculoCreateDto dto)
        {
            var veiculo = _mapper.Map<Veiculo>(dto);

            _context.Veiculos.Add(veiculo);
            await _context.SaveChangesAsync();

            await _context.Entry(veiculo).Reference(v => v.Cliente).LoadAsync();

            return _mapper.Map<VeiculoResponseDto>(veiculo);
        }

        public async Task<List<VeiculoResumoDto>>
            GetVeiculosByClienteAsync(int clienteId)
        {
            return await _context.Veiculos
                .Where(v => v.ClienteId == clienteId)
                .Select(v => new VeiculoResumoDto
                {
                    VeiculoId = v.VeiculoId,
                    Placa = v.Placa,
                    Marca = v.Marca,
                    Modelo = v.Modelo
                })
                .ToListAsync();
        }

        public async Task<bool> UpdateAsync(int id, VeiculoUpdateDto dto)
        {
            var veiculo = await _context.Veiculos.FindAsync(id);
            if (veiculo == null)
                return false;

            _mapper.Map(dto, veiculo);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var veiculo = await _context.Veiculos.FindAsync(id);
            if (veiculo == null)
                return false;

            _context.Veiculos.Remove(veiculo);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
