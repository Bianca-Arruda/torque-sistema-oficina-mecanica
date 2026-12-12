using Backend.DTOs.Agendamento;

namespace Backend.Services.Interfaces
{
    public interface IAgendamentoService
    {
        Task<IEnumerable<AgendamentoResponseDto>> GetAllAsync();
        Task<AgendamentoResponseDto?> GetByIdAsync(int id);
        Task<AgendamentoResponseDto> CreateAsync(AgendamentoCreateDto dto);
        Task<bool> UpdateAsync(int id, AgendamentoUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
