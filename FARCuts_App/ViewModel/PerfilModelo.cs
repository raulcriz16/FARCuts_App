
using Microsoft.Extensions.DependencyInjection;
using FARCuts_App.Services;
using FARCuts_App.Views;

namespace FARCuts_App.ViewModels
{
    public class PerfilModelo : ModeloBase
    {
        private readonly UsuariosServicio usuariosServicio;
        private readonly IServiceProvider servicios;

        private string nombre = "Usuario";
        private string correo = "";

        public string Nombre
        {
            get => nombre;
            set => CambiarPropiedad(ref nombre, value);
        }

        public string Correo
        {
            get => correo;
            set => CambiarPropiedad(ref correo, value);
        }

        public Comando CerrarSesionComando { get; }

        public PerfilModelo(
            UsuariosServicio usuariosServicio,
            IServiceProvider servicios)
        {
            this.usuariosServicio = usuariosServicio;
            this.servicios = servicios;

            CerrarSesionComando = new Comando(
                async () => await CerrarSesion());

            _ = CargarPerfil();
        }

        private async Task CargarPerfil()
        {
            string? id = await usuariosServicio.ObtenerSesionAsync();

            if (string.IsNullOrEmpty(id))
                return;

            var usuario = await usuariosServicio.ObtenerUsuarioPorIdAsync(id);

            if (usuario != null)
            {
                Nombre = usuario.Nombre;
                Correo = usuario.Correo;
            }
        }

        private async Task CerrarSesion()
        {
            bool respuesta = await Application.Current!
                .Windows[0].Page!
                .DisplayAlert(
                    "Cerrar sesión",
                    "¿Estás seguro de que deseas cerrar sesión?",
                    "Sí",
                    "No");

            if (!respuesta)
                return;

            usuariosServicio.CerrarSesion();

            Application.Current!.Windows[0].Page =
                new NavigationPage(
                    servicios.GetRequiredService<InicioSesion>());
        }
    }
}
