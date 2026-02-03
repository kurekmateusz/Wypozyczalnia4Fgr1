using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wypozyczalnia4Fgr1
{
    public abstract class Pojazd
    {
        protected string marka;
        protected ushort rokProdukcji;
        public Pojazd(string marka, ushort rokProdukcji)
        {
            this.marka = marka;
            this.rokProdukcji = rokProdukcji;
        }

        public abstract double ObliczKosztWynajmu(int dni);

        public virtual string Opis()
        {
            return $"Opis pojazdu: {this.marka}, rok produkcji: {this.rokProdukcji}";
        }
    }
}
