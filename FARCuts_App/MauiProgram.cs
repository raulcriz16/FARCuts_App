
using Microsoft.Extensions.Logging;
using FARCuts_App.Services;
using FARCuts_App.ViewModels;
using FARCuts_App.Views;

namespace FARCuts_App
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // SERVICIOS
            builder.Services.AddSingleton<DatosBarber>();
            builder.Services.AddSingleton<UsuariosServicio>();
            builder.Services.AddSingleton<NavegacionServicio>();

            // MODELOS DE VISTA
            builder.Services.AddTransient<InicioModelo>();
            builder.Services.AddTransient<AgendarModelo>();
            builder.Services.AddTransient<CitasModelo>();
            builder.Services.AddTransient<PagosModelo>();
            builder.Services.AddTransient<InicioSesionModelo>();
            builder.Services.AddTransient<RegistroModelo>();
            builder.Services.AddTransient<PerfilModelo>();

            // PANTALLAS PRINCIPALES
            builder.Services.AddSingleton<Inicio>();
            builder.Services.AddSingleton<Agendar>();
            builder.Services.AddSingleton<MisCitas>();
            builder.Services.AddSingleton<Pagos>();
            builder.Services.AddSingleton<Perfil>();

            // PANTALLAS DE AUTENTICACIÓN
            builder.Services.AddTransient<InicioSesion>();
            builder.Services.AddTransient<Registro>();

            // NAVEGACIÓN PRINCIPAL
            builder.Services.AddSingleton<AppShell>();


            return builder.Build();
        }
    }
}
