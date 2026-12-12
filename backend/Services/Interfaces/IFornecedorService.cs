using Backend.DTOs.Fornecedor;

namespace Backend.Services.Interfaces
{
    public interface IFornecedorService
    {
        Task<List<FornecedorResponseDto>> GetAllAsync();

        Task<FornecedorResponseDto?> GetByIdAsync(int id);

        Task<FornecedorResponseDto> CreateAsync(FornecedorCreateDto dto);

        Task<bool> UpdateAsync(int id, FornecedorUpdateDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
