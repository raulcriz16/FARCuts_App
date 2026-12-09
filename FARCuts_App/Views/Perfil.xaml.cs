
using FARCuts_App.ViewModels;

namespace FARCuts_App.Views
{
    public partial class Perfil : ContentPage
    {
        public Perfil(PerfilModelo modelo)
        {
            InitializeComponent();
            BindingContext = modelo;
        }
    }
}
