using CadastroEventos.Models;

namespace CadastroEventos;

public partial class MainPage : ContentPage
{
    public Evento Evento { get; set; }

    public MainPage()
    {
        InitializeComponent();

        Evento = new Evento();
        BindingContext = Evento;
    }

    private async void Btn_Clicked(object sender, EventArgs e)
    {
        Evento.Nome = txtNome.Text;
        Evento.NumeroParticipantes = txtParticipantes.Text;
        Evento.CustoPorParticipante = txtCusto.Text;
        Evento.Local = txtLocal.Text;

        
        Evento.DataInicio = Evento.DataInicio == default ? DateTime.Today : Evento.DataInicio;
        Evento.DataFim = Evento.DataFim == default ? DateTime.Today : Evento.DataFim;

        await Navigation.PushAsync(new ResumoEvento(Evento));
    }
}