namespace CadastroEventos.Models;

public class Evento
{
    public string Nome { get; set; }

    // 🔥 CORREÇÃO PRINCIPAL: evita datas inválidas no binding
    public DateTime DataInicio { get; set; } = DateTime.Today;
    public DateTime DataFim { get; set; } = DateTime.Today;

    public string NumeroParticipantes { get; set; }
    public string Local { get; set; }
    public string CustoPorParticipante { get; set; }

    public int DuracaoDias
    {
        get
        {
            return (DataFim - DataInicio).Days;
        }
    }

    public double CustoTotal
    {
        get
        {
            int.TryParse(NumeroParticipantes, out int p);
            double.TryParse(CustoPorParticipante, out double c);
            return p * c;
        }
    }
}