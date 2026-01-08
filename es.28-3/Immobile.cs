using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace es._28_3
{
    public abstract class Immobile
    {
        public Immobile(Guid id, string indirizzo, int cap, string città, int superficie)
        {
            IdAlfanumerico = id;
            Indirizzo = indirizzo;
            Cap = cap;
            Città = città;
            Superficie = superficie;
        }

        public System.Guid IdAlfanumerico { get; set; }
        
        public string Indirizzo { get; set; }
        
        public int Cap { get; set; }

        public string Città { get; set; }
        
        public int Superficie { get; set; }
        
        public override string ToString()
        {
            return $"Id:{IdAlfanumerico} Indirizzo:{Indirizzo} Cap:{Cap} Città:{Città} Superficie:{Superficie}";
        }
    }
}