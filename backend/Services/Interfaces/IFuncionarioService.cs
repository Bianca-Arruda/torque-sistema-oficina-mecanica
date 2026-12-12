using Backend.DTOs.Funcionario;
using Backend.Models;

namespace Backend.Services.Interfaces
{
    public interface IFuncionarioService
    {

        Task<FuncionarioResponseDto> CreateAsync(FuncionarioCreateDto dto);
        Task<List<FuncionarioResponseDto>> GetAllAsync();
        Task<FuncionarioResponseDto?> GetByIdAsync(int id);
        Task<FuncionarioResponseDto?> UpdateAsync(int id, FuncionarioUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
