using Backend.DTOs.Veiculo;

namespace Backend.Services.Interfaces
{
    public interface IVeiculoService
    {
        Task<List<VeiculoResponseDto>> GetAllAsync();
        Task<VeiculoResponseDto?> GetByIdAsync(int id);
        Task<VeiculoResponseDto> CreateAsync(VeiculoCreateDto dto);
        Task<bool> UpdateAsync(int id, VeiculoUpdateDto dto);
        Task<bool> DeleteAsync(int id);

        Task<List<VeiculoResumoDto>>GetVeiculosByClienteAsync(int clienteId);
    }
}
