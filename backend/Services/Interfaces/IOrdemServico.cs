using Backend.DTOs.OrdemServico;

namespace Backend.Services.Interfaces
{
    public interface IOrdemServicoService
    {
        Task<IEnumerable<OrdemServicoResponseDto>> GetAllAsync();
        Task<OrdemServicoResponseDto?> GetByIdAsync(int id);
        Task<OrdemServicoResponseDto> CreateAsync(OrdemServicoCreateDto dto);
        //Task<bool> UpdateAsync(int id, OrdemServicoUpdateDto dto);
        
        Task<OrdemServicoResponseDto?> UpdateAsync(
    int id,
    OrdemServicoUpdateDto dto
);

Task<bool> TemPagamentoAsync(int ordemServicoId);
        Task<bool> DeleteAsync(int id);
    }
}
