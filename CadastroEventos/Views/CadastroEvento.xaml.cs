using Microsoft.Maui.Controls;

namespace CadastroEventos;

public partial class CadastroEvento : ContentPage
{
    public CadastroEvento()
    {
        InitializeComponent();
    }

    private async void Finalizar_Clicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("Sucesso", "Evento cadastrado!", "OK");
    }
}