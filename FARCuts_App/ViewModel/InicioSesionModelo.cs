
using Microsoft.Extensions.DependencyInjection;
using FARCuts_App.Services;
using FARCuts_App.Views;

namespace FARCuts_App.ViewModels
{
    public class InicioSesionModelo : ModeloBase
    {
        private readonly UsuariosServicio usuariosServicio;
        private readonly IServiceProvider servicios;

        private string correo = "";
        private string contrasena = "";

        public string Correo
        {
            get => correo;
            set => CambiarPropiedad(ref correo, value);
        }

        public string Contrasena
        {
            get => contrasena;
            set => CambiarPropiedad(ref contrasena, value);
        }

        public Comando IniciarSesionComando { get; }
        public Comando IrRegistroComando { get; }

        public InicioSesionModelo(
            UsuariosServicio usuariosServicio,
            IServiceProvider servicios)
        {
            this.usuariosServicio = usuariosServicio;
            this.servicios = servicios;

            IniciarSesionComando = new Comando(
                async () => await IniciarSesion());

            IrRegistroComando = new Comando(IrRegistro);
        }

        private async Task IniciarSesion()
        {
            var resultado = await usuariosServicio.IniciarSesionAsync(
                Correo,
                Contrasena);

            var pagina = Application.Current!.Windows[0].Page!;

            if (!resultado.Exito)
            {
                await pagina.DisplayAlert(
                    "Inicio de sesión",
                    resultado.Mensaje,
                    "Aceptar");

                return;
            }

            await pagina.DisplayAlert(
                "Bienvenido",
                "Sesión iniciada correctamente.",
                "Aceptar");

            Application.Current.Windows[0].Page =
                servicios.GetRequiredService<AppShell>();
        }

        private void IrRegistro()
        {
            Application.Current!.Windows[0].Page =
                new NavigationPage(
                    servicios.GetRequiredService<Registro>());
        }
    }
}
