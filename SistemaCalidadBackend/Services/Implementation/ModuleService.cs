using SistemaCalidadBackend.Models.request;
using SistemaCalidadBackend.Models.response;
using SistemaCalidadBackend.Repositories.Interface;
using SistemaCalidadBackend.Services.Interface;

namespace SistemaCalidadBackend.Services.Implementation
{
    public class ModuleService : iModuleService
    {
        private readonly iModuleRepository _moduleRepository;

        public ModuleService(iModuleRepository moduleRepository)
        {
            _moduleRepository = moduleRepository;
        }

        public async Task<ModuloUsuarioResponse> GetUserModulesAsync(ModuloUsuarioRequest dataRequest)
        {
            return await _moduleRepository.GetUserModulesAsync(dataRequest);
        }
    }
}
