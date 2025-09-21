using Dapper;
using Npgsql;
using SistemaCalidadBackend.Models.request;
using SistemaCalidadBackend.Models.response;
using SistemaCalidadBackend.Repositories.Interface;
using System.Net;

namespace SistemaCalidadBackend.Repositories.Implementation
{
    public class ModuleRepository : iModuleRepository
    {
        private readonly NpgsqlConnection _connection;
        public ModuleRepository(NpgsqlConnection connection)
        {
            _connection = connection;
        }

        public async Task<ModuloUsuarioResponse> GetUserModulesAsync(ModuloUsuarioRequest dataRequest)
        {
            try
            {
                if (_connection.State != System.Data.ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                }

                var filtrosDatos = await _connection.QueryAsync<ModuloUsuarioResponseBD>(
                    "SELECT * FROM get_user_modules(@id)",
                    new
                    {
                        id = dataRequest.id
                    }
                );

                Console.WriteLine(filtrosDatos);

                if (filtrosDatos == null || !filtrosDatos.Any())
                {
                    return new ModuloUsuarioResponse()
                    {
                        codigo_respuesta = (int)HttpStatusCode.NoContent,
                        mensaje_respuesta = "No se encontraron módulos registrados."
                    };
                }

                return new ModuloUsuarioResponse()
                {
                    data = filtrosDatos.ToList(),
                    codigo_respuesta = (int)HttpStatusCode.OK,
                    mensaje_respuesta = "Datos obtenidos."
                };
            }
            catch (NpgsqlException ex) 
            {
                Console.WriteLine(ex.Message.ToString());
                return new ModuloUsuarioResponse()
                {
                    codigo_respuesta = (int)HttpStatusCode.InternalServerError,
                    mensaje_respuesta = "Error al obtener los Modulos. (1)"
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return new ModuloUsuarioResponse()
                {
                    codigo_respuesta = (int)HttpStatusCode.InternalServerError,
                    mensaje_respuesta = "Error al obtener los Modulos. (2)"
                };
            }
        }
    }
}