
using Microsoft.Extensions.DependencyInjection;
using FARCuts_App.Services;
using FARCuts_App.Views;

namespace FARCuts_App.ViewModels
{
    public class RegistroModelo : ModeloBase
    {
        private readonly UsuariosServicio usuariosServicio;
        private readonly IServiceProvider servicios;

        private string nombre = "";
        private string correo = "";
        private string contrasena = "";
        private string confirmarContrasena = "";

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

        public string Contrasena
        {
            get => contrasena;
            set => CambiarPropiedad(ref contrasena, value);
        }

        public string ConfirmarContrasena
        {
            get => confirmarContrasena;
            set => CambiarPropiedad(ref confirmarContrasena, value);
        }

        public Comando RegistrarComando { get; }
        public Comando VolverLoginComando { get; }

        public RegistroModelo(
            UsuariosServicio usuariosServicio,
            IServiceProvider servicios)
        {
            this.usuariosServicio = usuariosServicio;
            this.servicios = servicios;

            RegistrarComando = new Comando(
                async () => await Registrar());

            VolverLoginComando = new Comando(
                VolverLogin);
        }

        private async Task Registrar()
        {
            if (Contrasena != ConfirmarContrasena)
            {
                await Application.Current!.Windows[0].Page!
                    .DisplayAlert(
                        "Registro",
                        "Las contraseñas no coinciden.",
                        "Aceptar");

                return;
            }

            var resultado = await usuariosServicio.RegistrarAsync(
                Nombre,
                Correo,
                Contrasena);

            if (!resultado.Exito)
            {
                await Application.Current!.Windows[0].Page!
                    .DisplayAlert(
                        "Registro",
                        resultado.Mensaje,
                        "Aceptar");

                return;
            }

            await Application.Current!.Windows[0].Page!
                .DisplayAlert(
                    "Registro",
                    "Tu cuenta se creó correctamente.",
                    "Aceptar");

            Application.Current.Windows[0].Page =
                servicios.GetRequiredService<AppShell>();
        }

        private void VolverLogin()
        {
            Application.Current!.Windows[0].Page =
                new NavigationPage(
                    servicios.GetRequiredService<InicioSesion>());
        }
    }
}
