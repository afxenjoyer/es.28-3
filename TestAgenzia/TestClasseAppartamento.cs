using es._28_3;

namespace TestAgenzia;

[TestClass]
public class TestClasseAppartamento
{
    [TestMethod]
    public void TestToString()
    {
        var appartamento =
            new Appartamento(Guid.NewGuid(), "Esempio Indirizzo", 85046, "Esempio città", 120, 2, 1);

        Assert.AreEqual
        ($"Tipo:Appartamento Id:{appartamento.IdAlfanumerico} Indirizzo:{appartamento.Indirizzo} Cap:{appartamento.Cap} Città:{appartamento.Città} Superficie:{appartamento.Superficie} Numero Vani:{appartamento.NumVani} Numero Bagni:{appartamento.NumBagni}",
            appartamento.ToString());
    }
}