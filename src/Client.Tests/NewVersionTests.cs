namespace Tellurian.Trains.MeetingApp.Client.Tests;

[TestClass]
public sealed class NewVersionTests
{
    private static readonly Version Client = new(4, 0, 2, 0);

    [TestMethod]
    [DataRow("4.0.3.0", true)]
    [DataRow("4.1.0.0", true)]
    [DataRow("5.0", true)]
    [DataRow("4.0.2.0", false)]
    [DataRow("4.0.2.7", false)]
    [DataRow("4.0", false)]
    [DataRow("4.0.1", false)]
    [DataRow("", false)]
    [DataRow(null, false)]
    [DataRow("not a version", false)]
    public void ClientIsOlderOnlyThanANewerRelease(string? serverVersion, bool expected)
    {
        Assert.AreEqual(expected, Client.IsOlderThan(serverVersion));
    }

    [TestMethod]
    public void NewVersionIsLookedForOncePerServerVersion()
    {
        var target = new NewVersionCheck(Client);

        Assert.IsTrue(target.ShouldLookFor("4.0.3.0"));
        Assert.IsFalse(target.ShouldLookFor("4.0.3.0"));
        Assert.IsTrue(target.ShouldLookFor("4.0.4.0"));
    }

    [TestMethod]
    public void SameOrOlderServerVersionIsNotLookedFor()
    {
        var target = new NewVersionCheck(Client);

        Assert.IsFalse(target.ShouldLookFor("4.0.2.0"));
        Assert.IsFalse(target.ShouldLookFor("3.9.0.0"));
    }
}
