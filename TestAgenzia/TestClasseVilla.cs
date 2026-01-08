using es._28_3;

namespace TestAgenzia;

[TestClass]
public class TestClasseVilla
{
    [TestMethod]
    public void TestToString()
    {
        var villa =
            new Villa(Guid.NewGuid(), "Esempio Indirizzo", 85046, "Esempio città", 120, 2, 1, 40);

        Assert.AreEqual
        ($"Tipo:Villa Id:{villa.IdAlfanumerico} Indirizzo:{villa.Indirizzo} Cap:{villa.Cap} Città:{villa.Città} Superficie:{villa.Superficie} Numero Vani:{villa.NumVani} Numero Bagni:{villa.NumBagni} Dimensione Giardino: {villa.DimensioneGiardino}",
            villa.ToString());
    }
}