
using FARCuts_App.Services;
using FARCuts_App.Views;

namespace FARCuts_App
{
    public partial class App : Application
    {
        private readonly IServiceProvider servicios;
        private readonly UsuariosServicio usuariosServicio;

        public App(
            IServiceProvider servicios,
            UsuariosServicio usuariosServicio)
        {
            InitializeComponent();

            this.servicios = servicios;
            this.usuariosServicio = usuariosServicio;
        }

        protected override Window CreateWindow(
            IActivationState? activationState)
        {
            NavigationPage paginaLogin = new NavigationPage(
                servicios.GetRequiredService<InicioSesion>())
            {
                BarBackgroundColor = Color.FromArgb("#101010"),
                BarTextColor = Color.FromArgb("#D4AF37")
            };

            Window ventana = new Window(paginaLogin);

            _ = ComprobarSesion(ventana);

            return ventana;
        }

        private async Task ComprobarSesion(Window ventana)
        {
            try
            {
                string? id = await usuariosServicio.ObtenerSesionAsync();

                if (!string.IsNullOrEmpty(id))
                {
                    var usuario =
                        await usuariosServicio.ObtenerUsuarioPorIdAsync(id);

                    if (usuario != null)
                    {
                        ventana.Page =
                            servicios.GetRequiredService<AppShell>();

                        return;
                    }

                    usuariosServicio.CerrarSesion();
                }
            }
            catch (Exception)
            {
                usuariosServicio.CerrarSesion();
            }
        }
    }
}
