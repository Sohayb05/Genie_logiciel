using CentreFormation.Business;

namespace CentreFormation.Tests;

[TestClass]
public class ExempleServiceTests
{
    [TestMethod]
    public void GetMessage_RenvoieUnMessage() =>
        Assert.AreEqual("L'application est prête.", new ExempleService().GetMessage());
}
