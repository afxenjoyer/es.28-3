using es._28_3;

namespace TestAgenzia
{
    [TestClass]
    public class TestClasseAgenzia
    {
        [TestMethod]
        public void TestAggiungiImmobile()
        {
            // La funzione AggiungiImmobile() deve funzionare (non lanciare un exception)
            var boxEsempio = 
                new Box(Guid.NewGuid(), "Esempio Indirizzo", 85046, "Esempio città", 120, 2);

            var agenziaEsempio = new Agenzia();
            agenziaEsempio.Immobili = new Dictionary<Guid, Immobile>();

            agenziaEsempio.AggiungiImmobile(boxEsempio);
            
            Assert.IsTrue(agenziaEsempio.Immobili.ContainsKey(boxEsempio.IdAlfanumerico));
        }

        [TestMethod]
        [ExpectedException(typeof(Exception), "Questo immobile è gia nella lista")]
        public void TestAggiungiImmobileException()
        {
            // La funzione AggiungiImmobile() deve lanciare un exception se l'immobile da inserire è gia nel dizionario
            var boxEsempio =
                new Box(Guid.NewGuid(), "Esempio Indirizzo", 85046, "Esempio città", 120, 2);

            var agenziaEsempio = new Agenzia();
            agenziaEsempio.Immobili = new Dictionary<Guid, Immobile>()
            {
                {boxEsempio.IdAlfanumerico, boxEsempio}
            };
            agenziaEsempio.AggiungiImmobile(boxEsempio);
        }

        [TestMethod]
        public void TestCercaImmobile()
        {
            // La funzione CercaImmobile() deve funzionare (non lanciare un exception)
            var boxEsempio =
                new Box(Guid.NewGuid(), "Esempio Indirizzo", 85046, "Esempio città", 120, 2);

            var agenziaEsempio = new Agenzia();
            agenziaEsempio.Immobili = new Dictionary<Guid, Immobile>();

            agenziaEsempio.AggiungiImmobile(boxEsempio);
            string stringaImmobile = agenziaEsempio.CercaImmobile(boxEsempio.IdAlfanumerico);

            Assert.AreEqual(boxEsempio.ToString(), stringaImmobile);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception), "L'immobile non è nella lista")]
        public void TestCercaImmobileException()
        {
            // La funzione CercaImmobile() deve lanciare un exception se l'immobile da inserire non è nel dizionario
            var boxEsempio =
                new Box(Guid.NewGuid(), "Esempio Indirizzo", 85046, "Esempio città", 120, 2);

            var appartamentoEsempio =
                new Appartamento(Guid.NewGuid(), "Esempio Indirizzo", 41058, "Città2", 140, 1, 2);

            var agenziaEsempio = new Agenzia();
            agenziaEsempio.Immobili = new Dictionary<Guid, Immobile>();

            agenziaEsempio.AggiungiImmobile(boxEsempio);
            agenziaEsempio.CercaImmobile(appartamentoEsempio.IdAlfanumerico);
        }
    }
}