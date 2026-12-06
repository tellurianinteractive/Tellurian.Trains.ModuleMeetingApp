namespace Tellurian.Trains.MeetingApp.Client.Tests;

[TestClass]
public sealed class NewClockSettingsTests
{
    [TestMethod]
    public void NewClockHasUniqueNameAndGeneratedPasswords()
    {
        var settings = NewClockSettings.Create("Klocka");

        Assert.MatchesRegex("^Klocka[0-9]{3}$", settings.Name!);
        Assert.MatchesRegex("^[A-Z1-9]{8}$", settings.AdministratorPassword);
        Assert.MatchesRegex("^[A-Z1-9]{4}$", settings.UserPassword);
        Assert.AreEqual("06:00", settings.StartTime);
    }

    [TestMethod]
    public void PasswordsUseTheWholeAlphabet()
    {
        var characters = string.Concat(Enumerable.Range(0, 400).Select(_ => NewClockSettings.Create("Clock").AdministratorPassword));

        Assert.Contains('J', characters);
        Assert.Contains('W', characters);
        Assert.Contains('9', characters);
    }
}
