using es._28_3;

namespace TestAgenzia;

[TestClass]
public class TestClasseBox
{
    [TestMethod]
    public void TestToString()
    {
        var box =
            new Box(Guid.NewGuid(), "Esempio Indirizzo", 85046, "Esempio città", 120, 2);

        Assert.AreEqual
            ($"Tipo:Box Id:{box.IdAlfanumerico} Indirizzo:{box.Indirizzo} Cap:{box.Cap} Città:{box.Città} Superficie:{box.Superficie} Numero Posti Auto:{box.NumPostiAuto}",
                box.ToString());
    }
}