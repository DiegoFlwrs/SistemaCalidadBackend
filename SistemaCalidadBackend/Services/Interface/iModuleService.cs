using SistemaCalidadBackend.Models.request;
using SistemaCalidadBackend.Models.response;

namespace SistemaCalidadBackend.Services.Interface
{
    public interface iModuleService
    {
        Task<ModuloUsuarioResponse> GetUserModulesAsync(ModuloUsuarioRequest moduloUsuario);
    }
}
