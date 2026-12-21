using System;

public class PagamentoEventArgs : EventArgs
{
    private decimal _importo;
    private bool _riuscito;
    private string _dettaglio;

    public decimal Importo
    {
        get {return _importo;}
    }

    public bool Riuscito
    {
        get {return _riuscito;}
    }

    public string Dettaglio
    {
        get {return _dettaglio;}
    }

    public PagamentoEventArgs(decimal importo, bool riuscito, string dettaglio)
    {
        _importo = importo;
        _riuscito = riuscito;
        _dettaglio = dettaglio;
    }
}

public interface IRimborsabile
{
    void Rimborsa(decimal importo);
}

public abstract class MetodoPagamento
{
    public string Intestatario;

    public event EventHandler<PagamentoEventArgs> PagamentoElaborato;

    protected MetodoPagamento(string intestatario)
    {
        Intestatario = intestatario;
    }

    public abstract void Paga(decimal importo);

    protected virtual void OnPagamentoElaborato(decimal importo, bool riuscito, string dettaglio)
    {
        PagamentoElaborato?.Invoke(this, new PagamentoEventArgs(importo, riuscito, dettaglio));
    }
}

public class CartaDiCredito : MetodoPagamento, IRimborsabile
{
    public decimal Plafond;

    public CartaDiCredito(string intestatario, decimal plafond) : base(intestatario)
    {
        Plafond = plafond;
    }

    public override void Paga(decimal importo)
    {
        if (importo <= 0)
        {
            OnPagamentoElaborato(importo, false, "importo non valido");
            return;
        }

        if (importo <= Plafond)
        {
            Plafond = Plafond - importo;
            OnPagamentoElaborato(importo, true, "eseguito");
            return;
        } else
        {
            OnPagamentoElaborato(importo, false, "plafond insuff.");
            return;
        }
    }

    public void Rimborsa(decimal importo)
    {
        if (importo > 0)
        {
            Plafond += importo;
        }
    }
}

public class BuonoRegalo : MetodoPagamento
{
    public decimal Saldo;

    public BuonoRegalo(string intestatario, decimal saldo) : base(intestatario)
    {
        Saldo = saldo;
    }

    public override void Paga(decimal importo)
    {
        if (importo <= 0)
        {
            OnPagamentoElaborato(importo, false, "importo non valido");
            return;
        }

        if (importo <= Saldo)
        {
            Saldo = Saldo - importo;
            OnPagamentoElaborato(importo, true, "eseguito");
            return;
        } else
        {
            OnPagamentoElaborato(importo, false, "saldo insuff.");
            return;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        CartaDiCredito carta = new CartaDiCredito("Marco",  100);
        BuonoRegalo buono = new BuonoRegalo("Giulia", 50);
        carta.PagamentoElaborato += AvvisoPagamento;
        buono.PagamentoElaborato += AvvisoPagamento;

        carta.Paga(50);
        carta.Paga(20);
        carta.Rimborsa(40);

        buono.Paga(50);
        buono.Paga(20);
        
    }

    static void AvvisoPagamento(object sender, PagamentoEventArgs e)
    {
        MetodoPagamento metodo = (MetodoPagamento)sender;
        System.Console.WriteLine($"{metodo.Intestatario}: ha pagato {e.Importo} con codice: {e.Riuscito}. Eventuali dettagli: {e.Dettaglio}");
    }
}