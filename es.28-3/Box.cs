using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace es._28_3
{
    public class Box : Immobile
    {
        public Box(Guid id, string indirizzo, int cap, string città, int superficie, int postiAuto) :
            base(id, indirizzo, cap, città, superficie)
        {
            NumPostiAuto = postiAuto;
        }

        public int NumPostiAuto { get; set; }

        public override string ToString()
        {
            return $"Tipo:Box {base.ToString()} Numero Posti Auto:{NumPostiAuto}";
        }
    }
}