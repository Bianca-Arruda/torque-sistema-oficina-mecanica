using Backend.DTOs.Estoque;

namespace Backend.Services.Interfaces
{
    public interface IEstoqueService
    {
        Task<IEnumerable<EstoqueResponseDto>> GetAllAsync();
        Task<EstoqueResponseDto?> GetByIdAsync(int id);
        Task<EstoqueResponseDto> CreateAsync(EstoqueCreateDto dto);
        Task<bool> UpdateAsync(int id, EstoqueUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
