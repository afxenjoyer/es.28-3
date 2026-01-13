using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace es._28_3
{
    [XmlInclude(typeof(Box))]
    [XmlInclude(typeof(Appartamento))]
    [XmlInclude(typeof(Villa))]
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(Box),"Box")]
    [JsonDerivedType(typeof(Appartamento), "Appartamento")]
    [JsonDerivedType(typeof(Villa), "Villa")]
    public abstract class Immobile
    {
        public Immobile() { }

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