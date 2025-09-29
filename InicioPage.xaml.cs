using Microsoft.Toolkit.Uwp.Notifications;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace IPOkemon_RHL_EGV.Paginas
{
    public sealed partial class InicioPage : Page
    {
        public InicioPage()
        {
          this.InitializeComponent();
          
        }

        private void MostrarToast_Click(object sender, RoutedEventArgs e)
        {
            new ToastContentBuilder()
                .AddText("¡Has abierto IPOkemon!")
                .AddText("Explora tu Pokédex o entra a un duelo.")
                .Show();
        }
    }
}
