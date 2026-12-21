using System;

public class StampaEventArgs : EventArgs
{
    private int _pagine;
    private bool _riuscita;

    public int Pagine
    {
        get {return _pagine;}
    }

    public bool Riuscita
    {
        get {return _riuscita;}
    }

    public StampaEventArgs(int pagine, bool riuscita)
    {
        _pagine = pagine;
        _riuscita = riuscita;
    }
}

public interface IRifornibile
{
    void AggiungiFogli(int fogli);
}

public abstract class Stampante
{
    public string Modello;
    protected int Fogli;
    public event EventHandler<StampaEventArgs> StampaCompletata;

    protected Stampante(string modello, int fogli)
    {
        Modello = modello;
        Fogli = fogli;
    }

    public abstract void Stampa(int pagine);

    protected virtual void OnStampaCompletata(int pagine, bool riuscita)
    {
        StampaCompletata?.Invoke(this, new StampaEventArgs(pagine, riuscita));
    }
}

public class StampanteInkjet : Stampante
{
    public StampanteInkjet(string modello, int fogli) : base(modello, fogli) {}

    public override void Stampa(int pagine)
    {
        // stampa al massimo 5 pagine per volta. Se le pagine sono 5 o meno e ci sono abbastanza fogli, 
        // toglie i fogli ed evento true. Altrimenti evento false.

        if (pagine > 5)
        {
            OnStampaCompletata(pagine, false);
            return;
        } 

        if (pagine <= Fogli)
        {
            Fogli = Fogli - pagine;
            OnStampaCompletata(pagine, true);
        } else
        {
            OnStampaCompletata(pagine, false);
        }
    }
}

public class StampanteLaser : Stampante, IRifornibile
{
    public StampanteLaser(string modello, int fogli) : base(modello, fogli) {}

    public override void Stampa(int pagine)
    {
        if (pagine <= Fogli)
        {
            Fogli = Fogli - pagine;
            OnStampaCompletata(pagine, true);
        } else
        {
            OnStampaCompletata(pagine, false);
        }
    }

    public void AggiungiFogli(int fogli)
    {
        if (fogli > 0)
        {
            Fogli += fogli;
        }
    }
}

public class Ufficio
{
    public void Notifica(object sender, StampaEventArgs e)
    {
        Stampante stampante = (Stampante)sender;

        if (e.Riuscita)
        {
            Console.WriteLine(stampante.Modello + ": stampate " + e.Pagine + " pagine");
        }
        else
        {
            Console.WriteLine(stampante.Modello + ": stampa di " + e.Pagine + " pagine NON riuscita");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        StampanteLaser laser = new StampanteLaser("Laser HP", 10);
        StampanteInkjet inkjet = new StampanteInkjet("Inkjet Epson", 20);
        Ufficio ufficio = new Ufficio();

        laser.StampaCompletata += ufficio.Notifica;
        inkjet.StampaCompletata += ufficio.Notifica;
        laser.Stampa(8);
        laser.Stampa(5);
        laser.AggiungiFogli(10);
        laser.Stampa(5);

        inkjet.Stampa(4);
        inkjet.Stampa(7);

        inkjet.StampaCompletata -= ufficio.Notifica;
        inkjet.Stampa(2);
    }
}

