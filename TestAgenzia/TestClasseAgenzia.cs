using es._28_3;

namespace TestAgenzia
{
    [TestClass]
    public class TestClasseAgenzia
    {
        [TestMethod]
        public void TestSerializzaXml()
        {
            // La funzione SerializzaXml() deve creare un file XML per poi usarlo per serializzare i suoi dati
            string pathFile = ".\\agenzia.xml";

            var boxEsempio =
                new Box(Guid.NewGuid(), "Esempio Indirizzo", 85046, "Esempio città", 120, 2);

            var appartamentoEsempio =
                new Appartamento(Guid.NewGuid(), "Esempio Indirizzo", 41058, "Città2", 140, 1, 2);

            var agenziaEsempio = new Agenzia();
            agenziaEsempio.Immobili = new List<Immobile>();

            agenziaEsempio.AggiungiImmobile(boxEsempio);
            agenziaEsempio.AggiungiImmobile(appartamentoEsempio);

            agenziaEsempio.SerializzaXml(pathFile);
            Assert.IsNotNull(File.ReadAllText(pathFile));
        }

        [TestMethod]
        public void TestDeserializzaXml()
        {
            // Il test deve essere eseguito dopo il test TestSerializzaXml()
            // La funzione DeserializzaXml() deve leggere un file XML da cui deserializzare i dati
            string pathFile = ".\\agenzia.xml";

            var boxEsempio =
                new Box(Guid.NewGuid(), "Esempio Indirizzo", 85046, "Esempio città", 120, 2);

            var agenziaEsempio = new Agenzia();
            agenziaEsempio.Immobili = new List<Immobile>();

            agenziaEsempio = Agenzia.DeserializzaXml(pathFile);
            Assert.AreEqual(boxEsempio.Indirizzo, agenziaEsempio.Immobili[0].Indirizzo);
        }

        [TestMethod]
        [ExpectedException(typeof(FileNotFoundException), "Il file da deserializzare non è stato trovato")]
        public void TestDeserializzaXmlException()
        {
            // La funzione DeserializzaXml() deve lanciare una FileNotFoundException perché il file che sta cercando non esiste
            string pathFile = ".\\agenzia2.xml";

            var agenziaEsempio = new Agenzia();
            agenziaEsempio.Immobili = new List<Immobile>();

            agenziaEsempio = Agenzia.DeserializzaXml(pathFile);
        }

        [TestMethod]
        public void TestSerializzaJson()
        {
            // La funzione SerializzaJson() deve creare un file JSON per poi usarlo per serializzare i suoi dati
            string pathFile = ".\\agenzia.json";

            var boxEsempio =
                new Box(Guid.NewGuid(), "Esempio Indirizzo", 85046, "Esempio città", 120, 2);

            var appartamentoEsempio =
                new Appartamento(Guid.NewGuid(), "Esempio Indirizzo", 41058, "Città2", 140, 1, 2);

            var agenziaEsempio = new Agenzia();
            agenziaEsempio.Immobili = new List<Immobile>();

            agenziaEsempio.AggiungiImmobile(boxEsempio);
            agenziaEsempio.AggiungiImmobile(appartamentoEsempio);

            agenziaEsempio.SerializzaJson(pathFile);
            Assert.IsNotNull(File.ReadAllText(pathFile));
        }

        [TestMethod]
        public void TestDeserializzaJson()
        {
            // Il test deve essere eseguito dopo TestSerializzaJson()
            // La funzione DeserializzaJson() deve leggere un file JSON da cui deserializzare i dati
            string pathFile = ".\\agenzia.json";

            var boxEsempio =
                new Box(Guid.NewGuid(), "Esempio Indirizzo", 85046, "Esempio città", 120, 2);

            var agenziaEsempio = new Agenzia();
            agenziaEsempio.Immobili = new List<Immobile>();

            agenziaEsempio = Agenzia.DeserializzaJson(pathFile);
            Assert.AreEqual(boxEsempio.Indirizzo, agenziaEsempio.Immobili[0].Indirizzo);
        }

        [TestMethod]
        [ExpectedException(typeof(FileNotFoundException), "Il file da deserializzare non è stato trovato")]
        public void TestDeserializzaJsonException()
        {
            // La funzione DeserializzaXml() deve lanciare una FileNotFoundException perché il file che sta cercando non esiste
            string pathFile = ".\\agenzia2.json";

            var agenziaEsempio = new Agenzia();
            agenziaEsempio = Agenzia.DeserializzaJson(pathFile);
        }

        [TestMethod]
        public void TestAggiungiImmobile()
        {
            // La funzione AggiungiImmobile() deve funzionare (non lanciare un exception)
            var boxEsempio = 
                new Box(Guid.NewGuid(), "Esempio Indirizzo", 85046, "Esempio città", 120, 2);

            var agenziaEsempio = new Agenzia();
            agenziaEsempio.Immobili = new List<Immobile>();

            agenziaEsempio.AggiungiImmobile(boxEsempio);
            
            Assert.IsTrue(agenziaEsempio.Immobili.Contains(boxEsempio));
        }

        [TestMethod]
        [ExpectedException(typeof(Exception), "Questo immobile è gia nella lista")]
        public void TestAggiungiImmobileException()
        {
            // La funzione AggiungiImmobile() deve lanciare un exception se l'immobile da inserire è gia nel dizionario
            var boxEsempio =
                new Box(Guid.NewGuid(), "Esempio Indirizzo", 85046, "Esempio città", 120, 2);

            var agenziaEsempio = new Agenzia();
            agenziaEsempio.Immobili = new List<Immobile>() {boxEsempio};
            agenziaEsempio.AggiungiImmobile(boxEsempio);
        }

        [TestMethod]
        public void TestCercaImmobile()
        {
            // La funzione CercaImmobile() deve funzionare (non lanciare un exception)
            var boxEsempio =
                new Box(Guid.NewGuid(), "Esempio Indirizzo", 85046, "Esempio città", 120, 2);

            var agenziaEsempio = new Agenzia();
            agenziaEsempio.Immobili = new List<Immobile>();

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
            agenziaEsempio.Immobili = new List<Immobile>();

            agenziaEsempio.AggiungiImmobile(boxEsempio);
            agenziaEsempio.CercaImmobile(appartamentoEsempio.IdAlfanumerico);
        }
    }
}