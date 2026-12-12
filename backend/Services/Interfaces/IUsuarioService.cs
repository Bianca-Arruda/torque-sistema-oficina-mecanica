using Backend.DTOs.Usuario;

namespace Backend.Services.Interfaces
{
    public interface IUsuarioService
    {
        Task<IEnumerable<UsuarioListDto>> GetAllAsync();
        Task<UsuarioListDto?> GetByIdAsync(int id);
        Task<UsuarioResponseDto> CreateAsync(UsuarioCreateDto dto);
        Task<bool> UpdateAsync(int id, UsuarioCreateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
