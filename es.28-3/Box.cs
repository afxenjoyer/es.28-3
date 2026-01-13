using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace es._28_3
{
    public class Box : Immobile
    {
        public Box() {}

        public Box(Guid id, string indirizzo, int cap, string città, int superficie, int postiAuto) :
            base(id, indirizzo, cap, città, superficie)
        {
            NumPostiAuto = postiAuto;
        }

        [XmlElement]
        public int NumPostiAuto { get; set; }

        public override string ToString()
        {
            return $"Tipo:Box {base.ToString()} Numero Posti Auto:{NumPostiAuto}";
        }
    }
}