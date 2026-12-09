
using FARCuts_App.ViewModels;

namespace FARCuts_App.Views
{
    public partial class Agendar : ContentPage
    {
        public Agendar(AgendarModelo modelo)
        {
            InitializeComponent();

            BindingContext = modelo;
        }
    }
}
