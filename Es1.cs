using System;

namespace Distributori
{
    public class ScorteEventArgs : EventArgs
    {
        private int _rimasti;
        private bool _venduto;

        public ScorteEventArgs(int rimasti, bool venduto)
        {
            _rimasti = rimasti;
            _venduto = venduto;
        }

        public int Rimasti
        {
            get { return _rimasti; }
        }

        public bool Venduto
        {
            get { return _venduto; }
        }
    }

    public interface IRicaricabile
    {
        void Ricarica(int pezzi);
    }

    public abstract class Distributore
    {
        private string _luogo;
        private int _pezzi;

        public event EventHandler<ScorteEventArgs> ScorteBasse;

        protected Distributore(string luogo, int pezzi)
        {
            _luogo = luogo;
            _pezzi = pezzi;
        }

        public string Luogo
        {
            get { return _luogo; }
        }

        protected int Pezzi
        {
            get { return _pezzi; }
            set { _pezzi = value; }
        }

        public abstract void Vendi();

        protected virtual void OnScorteBasse(int rimasti, bool venduto)
        {
            ScorteEventArgs e = new ScorteEventArgs(rimasti, venduto);

            ScorteBasse?.Invoke(this, e);
        }
    }

    public class DistributoreBevande : Distributore, IRicaricabile
    {
        public DistributoreBevande(string luogo, int pezzi) : base(luogo, pezzi)
        {
        }

        public override void Vendi()
        {
            if (Pezzi == 0)
            {
                OnScorteBasse(0, false);
            }
            else
            {
                Pezzi = Pezzi - 1;

                if (Pezzi <= 2)
                {
                    OnScorteBasse(Pezzi, true);
                }
            }
        }

        public void Ricarica(int pezzi)
        {
            if (pezzi > 0)
            {
                Pezzi = Pezzi + pezzi;
            }
        }
    }

    public class DistributoreSnack : Distributore
    {
        public DistributoreSnack(string luogo, int pezzi) : base(luogo, pezzi)
        {
        }

        public override void Vendi()
        {
            if (Pezzi == 0)
            {
                OnScorteBasse(0, false);
            }
            else
            {
                Pezzi = Pezzi - 1;

                if (Pezzi <= 1)
                {
                    OnScorteBasse(Pezzi, true);
                }
            }
        }
    }

    public class Tecnico
    {
        public void Avvisa(object sender, ScorteEventArgs e)
        {
            Distributore distributore = (Distributore)sender;

            if (e.Venduto)
            {
                Console.WriteLine(distributore.Luogo + ": restano " + e.Rimasti + " pezzi");
            }
            else
            {
                Console.WriteLine(distributore.Luogo + ": VUOTO, vendita non riuscita");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            DistributoreBevande bevande = new DistributoreBevande("Atrio", 4);
            DistributoreSnack snack = new DistributoreSnack("Palestra", 3);
            Tecnico tecnico = new Tecnico();

            bevande.ScorteBasse += tecnico.Avvisa;
            snack.ScorteBasse += tecnico.Avvisa;

            bevande.Vendi();
            bevande.Vendi();
            bevande.Vendi();
            bevande.Ricarica(10);

            snack.Vendi();
            snack.Vendi();
            snack.Vendi();
            snack.Vendi();

            snack.ScorteBasse -= tecnico.Avvisa;
            snack.Vendi();
        }
    }
}