using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaCalidadBackend.Models.request;
using SistemaCalidadBackend.Services.Interface;

namespace SistemaCalidadBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ModuleController : Controller
    {
        private readonly iModuleService _moduleService;

        public ModuleController(iModuleService moduleService)
        {
            _moduleService = moduleService;
        }

        [HttpPost("listar")]
        public async Task<IActionResult> GetUserModules([FromBody] ModuloUsuarioRequest request)
        {
            var respuestaService = await _moduleService.GetUserModulesAsync(request);

            if (respuestaService.codigo_respuesta == 200)
            {
                return Ok(new
                {
                    codigo = respuestaService.codigo_respuesta,
                    mensaje = respuestaService.mensaje_respuesta,
                    respuestaService.data
                });
            }
            if (respuestaService.codigo_respuesta == 204)
            {
                return Ok(new
                {
                    codigo = respuestaService.codigo_respuesta,
                    mensaje = respuestaService.mensaje_respuesta
                });
            }
            else
            {
                return StatusCode(respuestaService.codigo_respuesta, new
                //return Ok(new
                {
                    codigo = respuestaService.codigo_respuesta,
                    mensaje = respuestaService.mensaje_respuesta
                });
            }
        }
    }
}
