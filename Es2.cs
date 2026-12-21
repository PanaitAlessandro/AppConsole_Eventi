using System;

namespace EsercizioA
{
    class BatteriaEventArgs : EventArgs
    {
        private int _livello;

        public BatteriaEventArgs(int livello)
        {
            _livello = livello;
        }

        public int Livello
        {
            get { return _livello; }
        }
    }

    interface IRicaricabile
    {
        void Ricarica();
    }

    abstract class Dispositivo
    {
        private string _nome;
        private int _batteria;

        public event EventHandler<BatteriaEventArgs> BatteriaBassa;

        protected Dispositivo(string nome, int batteria)
        {
            _nome = nome;
            _batteria = batteria;
        }

        public string Nome
        {
            get { return _nome; }
        }

        protected int Batteria
        {
            get { return _batteria; }
            set { _batteria = value; }
        }

        public abstract void Usa();

        protected virtual void OnBatteriaBassa(int livello)
        {
            BatteriaEventArgs e = new BatteriaEventArgs(livello);

            BatteriaBassa?.Invoke(this, e);
        }
    }

    class Smartphone : Dispositivo, IRicaricabile
    {
        public Smartphone(string nome, int batteria) : base(nome, batteria)
        {
        }

        public override void Usa()
        {
            Batteria = Batteria - 30;

            if (Batteria < 0)
            {
                Batteria = 0;
            }

            if (Batteria <= 20)
            {
                OnBatteriaBassa(Batteria);
            }
        }

        public void Ricarica()
        {
            Batteria = 100;
        }
    }

    class Cuffie : Dispositivo
    {
        public Cuffie(string nome, int batteria) : base(nome, batteria)
        {
        }

        public override void Usa()
        {
            Batteria = Batteria - 20;

            if (Batteria < 0)
            {
                Batteria = 0;
            }

            if (Batteria <= 20)
            {
                OnBatteriaBassa(Batteria);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Smartphone telefono = new Smartphone("Telefono", 70);
            Cuffie cuffie = new Cuffie("Cuffie", 50);

            telefono.BatteriaBassa += AvvisoBatteria;
            cuffie.BatteriaBassa += AvvisoBatteria;

            telefono.Usa();
            telefono.Usa();
            telefono.Ricarica();
            telefono.Usa();

            cuffie.Usa();
            cuffie.Usa();
            cuffie.Usa();

            cuffie.BatteriaBassa -= AvvisoBatteria;

            cuffie.Usa();
        }

        // static perché Main è static
        static void AvvisoBatteria(object sender, BatteriaEventArgs e)
        {
            Dispositivo dispositivo = (Dispositivo)sender;

            Console.WriteLine(dispositivo.Nome + ": batteria al " + e.Livello + "%");
        }
    }
}