
namespace FARCuts_App.Models
{
    public class Usuario
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string Nombre { get; set; } = "";

        public string Correo { get; set; } = "";

        public string ContrasenaHash { get; set; } = "";

        public string ContrasenaSalt { get; set; } = "";
    }
}
