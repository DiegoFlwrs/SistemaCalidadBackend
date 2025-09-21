using SistemaCalidadBackend.Models.request;
using SistemaCalidadBackend.Models.response;

namespace SistemaCalidadBackend.Repositories.Interface
{
    public interface iModuleRepository
    {
        Task<ModuloUsuarioResponse> GetUserModulesAsync(ModuloUsuarioRequest moduloUsuario);
    }
}
