namespace SistemaCalidadBackend.Models.response
{
    public class ModuloUsuarioResponse
    {
        public int codigo_respuesta { get; set; }
        public string mensaje_respuesta { get; set; }
        public List<ModuloUsuarioResponseBD> data { get; set; }
    }
    public class ModuloUsuarioResponseBD
    {
        public string username { get; set; }
        public string email { get; set; }
        public string module_name { get; set; }
        public string description { get; set; }
    }
}
