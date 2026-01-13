using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace es._28_3
{
    public class Appartamento : Immobile
    {
        public Appartamento() {}

        public Appartamento(Guid id, string indirizzo, int cap, string città, int superficie, int numVani, int numBagni) :
            base(id, indirizzo, cap, città, superficie)
        {
            NumVani = numVani;
            NumBagni = numBagni;
        }

        public int NumVani { get; set; }

        public int NumBagni { get; set; }

        public override string ToString()
        {
            return $"Tipo:Appartamento {base.ToString()} Numero Vani:{NumVani} Numero Bagni:{NumBagni}";
        }
    }
}