using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace es._28_3
{
    public class Agenzia
    {
        public System.Collections.Generic.Dictionary<System.Guid, Immobile> Immobili { get; set; }
        
        public void AggiungiImmobile(Immobile immobileDaAggiungere)
        {
            if (Immobili.ContainsKey(immobileDaAggiungere.IdAlfanumerico))
            {
                throw new Exception("Questo immobile è gia nella lista");
            }
            Immobili.Add(immobileDaAggiungere.IdAlfanumerico, immobileDaAggiungere);
        }

        public string CercaImmobile(System.Guid idImmobile)
        {
            if (Immobili.ContainsKey(idImmobile))
            {
                return Immobili[idImmobile].ToString();
            }
            throw new Exception("L'immobile non è nella lista");
        }
    }
}