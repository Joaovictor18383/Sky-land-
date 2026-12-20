using System.Windows;
using System.Windows.Controls;

namespace SkyLand.Pages;

public partial class AntivirusPage : UserControl
{
    public AntivirusPage()
    {
        InitializeComponent();
        Loaded += async (_, _) => await RefreshAsync();
    }

    private async void OnCheckClick(object sender, RoutedEventArgs e) => await RefreshAsync();

    private async Task RefreshAsync()
    {
        if (!CheckButton.IsEnabled) return;
        CheckButton.IsEnabled = false;
        Summary.Text = "Consultando a Segurança do Windows…";
        Products.ItemsSource = null;
        try
        {
            var products = await Task.Run(AntivirusService.Read).WaitAsync(TimeSpan.FromSeconds(15));
            Products.ItemsSource = products;
            Summary.Text = products.Count == 0
                ? "Nenhum antivírus foi informado pelo Windows. Não foi possível confirmar a proteção."
                : $"{products.Count} antivírus registrado(s). " + (products.Any(p => p.State == "Ativado")
                    ? "O Windows informa proteção ativada."
                    : "Nenhum deles informou proteção ativada. Confira a Segurança do Windows.") +
                  "\nÚltima consulta: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }
        catch (Exception ex)
        {
            Summary.Text = "Não foi possível consultar os antivírus. Tente novamente. " + UiHelper.FriendlyError(ex);
        }
        finally { CheckButton.IsEnabled = true; }
    }
}
