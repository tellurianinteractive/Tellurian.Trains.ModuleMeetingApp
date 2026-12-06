namespace Tellurian.Trains.MeetingApp.Client.Tests;

[TestClass]
public sealed class RegistrationExtensionsTests
{
    private static Registration Registration(string? userName = "Station", string? password = "secret", string display = "Digital") =>
        new() { UserName = userName, ClockName = "Demo", ClockPassword = password, Theme = "Dark", Display = display };

    [TestMethod]
    public void UserWithTheAdministratorPasswordIsAdministrator()
    {
        Assert.IsTrue(Registration().IsAdministratorOf("secret", isNewClock: false));
        Assert.IsFalse(Registration().IsAdministratorOf("other", isNewClock: false));
    }

    [TestMethod]
    public void UserNameIsRequiredForAdministration()
    {
        Assert.IsFalse(Registration(userName: null).IsAdministratorOf("secret", isNewClock: false));
        Assert.IsFalse(Registration(userName: ClockSettings.UnknownUserName).IsAdministratorOf("secret", isNewClock: false));
    }

    [TestMethod]
    public void CreatorOfANewClockIsAdministrator()
    {
        Assert.IsTrue(Registration(userName: null, password: null).IsAdministratorOf(null, isNewClock: true));
    }

    [TestMethod]
    public void AnalogueDisplayIsRecognised()
    {
        Assert.IsTrue(Registration(display: "Analogue").IsAnalogue());
        Assert.IsFalse(Registration().IsAnalogue());
        Assert.IsFalse(((Registration?)null).IsAnalogue());
    }
}
