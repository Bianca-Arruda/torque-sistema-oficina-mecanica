using Backend.DTOs.Configuracao;

namespace Backend.Services.Interfaces
{
    public interface IConfiguracaoService
    {
        Task<ConfiguracaoDto> GetAsync();
        Task UpdateAsync(ConfiguracaoDto dto);
    }
}