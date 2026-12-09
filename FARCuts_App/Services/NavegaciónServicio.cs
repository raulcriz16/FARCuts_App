
namespace FARCuts_App.Services
{
    public class NavegacionServicio
    {
        public async Task MostrarMensaje(
            string titulo,
            string mensaje)
        {
            await Shell.Current.DisplayAlert(
                titulo,
                mensaje,
                "Aceptar");
        }
    }
}
