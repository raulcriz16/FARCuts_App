
using FARCuts_App.Views;

namespace FARCuts_App
{
    public partial class AppShell : Shell
    {
        public AppShell(
            Inicio inicio,
            Agendar agendar,
            MisCitas citas,
            Pagos pagos,
            Perfil perfil)
        {
            InitializeComponent();

            TabBar barra = new TabBar();

            barra.Items.Add(new ShellContent
            {
                Title = "Inicio",
                Content = inicio 
            });

            barra.Items.Add(new ShellContent
            {
                Title = "Agendar",
                Content = agendar
            });

            barra.Items.Add(new ShellContent
            {
                Title = "Mis citas",
                Content = citas
            });

            barra.Items.Add(new ShellContent
            {
                Title = "Pagos",
                Content = pagos
            });

            barra.Items.Add(new ShellContent
            {
                Title = "Perfil",
                Content = perfil
            });

            Items.Add(barra);
        }
    }
}
