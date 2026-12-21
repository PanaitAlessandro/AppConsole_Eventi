using System;

namespace EsercizioB
{
    class PianoEventArgs : EventArgs
    {
        private int _piano;
        private bool _riuscito;

        public PianoEventArgs(int piano, bool riuscito)
        {
            _piano = piano;
            _riuscito = riuscito;
        }

        public int Piano
        {
            get { return _piano; }
        }

        public bool Riuscito
        {
            get { return _riuscito; }
        }
    }

    class Ascensore
    {
        private string _nome;
        private int _pianoAttuale;
        private int _pianoMassimo;

        public event EventHandler<PianoEventArgs> PianoRaggiunto;

        public Ascensore(string nome, int pianoMassimo)
        {
            _nome = nome;
            _pianoMassimo = pianoMassimo;
            _pianoAttuale = 0;
        }

        public string Nome
        {
            get { return _nome; }
        }

        public int PianoAttuale
        {
            get { return _pianoAttuale; }
        }

        public void VaiA(int piano)
        {
            if (piano >= 0 && piano <= _pianoMassimo)
            {
                _pianoAttuale = piano;
                OnPianoRaggiunto(piano, true);
            }
            else
            {
                OnPianoRaggiunto(piano, false);
            }
        }

        protected virtual void OnPianoRaggiunto(int piano, bool riuscito)
        {
            PianoEventArgs e = new PianoEventArgs(piano, riuscito);

            PianoRaggiunto?.Invoke(this, e);
        }
    }

    // classe a parte che ascolta l'evento
    class Display
    {
        public void Mostra(object sender, PianoEventArgs e)
        {
            Ascensore ascensore = (Ascensore)sender;

            if (e.Riuscito)
            {
                Console.WriteLine(ascensore.Nome + ": arrivato al piano " + e.Piano);
            }
            else
            {
                Console.WriteLine(ascensore.Nome + ": il piano " + e.Piano + " non esiste, resto al piano " + ascensore.PianoAttuale);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Ascensore ascensore = new Ascensore("Scala A", 5);
            Display display = new Display();

            ascensore.PianoRaggiunto += display.Mostra;

            ascensore.VaiA(3);
            ascensore.VaiA(9);
            ascensore.VaiA(0);

            ascensore.PianoRaggiunto -= display.Mostra;

            ascensore.VaiA(4);
        }
    }
}