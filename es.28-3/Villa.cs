using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace es._28_3
{
    public class Villa : Appartamento
    {
        public Villa() {}

        public Villa(Guid id, string indirizzo, int cap, string città, int superficie, int numVani, int numBagni, int dimensioneGiardino) :
            base(id, indirizzo, cap, città, superficie, numVani, numBagni)
        {
            DimensioneGiardino = dimensioneGiardino;
        }

        public int DimensioneGiardino { get; set; }

        public override string ToString()
        {
            return $"Tipo:Villa Id:{IdAlfanumerico} Indirizzo:{Indirizzo} Cap:{Cap} Città:{Città} Superficie:{Superficie} Numero Vani:{NumVani} Numero Bagni:{NumBagni} Dimensione Giardino: {DimensioneGiardino}";
        }
    }
}