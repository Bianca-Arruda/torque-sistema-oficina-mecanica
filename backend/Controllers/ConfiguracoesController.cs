using Backend.DTOs.Configuracao;
using Backend.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConfiguracoesController : ControllerBase
    {
        private readonly IConfiguracaoService _service;

        public ConfiguracoesController(IConfiguracaoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.GetAsync());
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ConfiguracaoDto dto)
        {
            await _service.UpdateAsync(dto);
            return Ok();
        }
    }
}