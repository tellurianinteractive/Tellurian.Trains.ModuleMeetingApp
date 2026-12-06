using Microsoft.Extensions.Options;

namespace Tellurian.Trains.MeetingApp.Clocks.Tests;

[TestClass]
public sealed class ClockServerTests
{
    readonly IOptions<ClockServerOptions> Options = Microsoft.Extensions.Options.Options.Create(new ClockServerOptions());
    private static readonly DateTimeOffset Now = new(2022, 12, 1, 12, 0, 0, TimeSpan.Zero);

    [TestMethod]
    public void AddsNewUser()
    {
        using var target = new ClockServer(Options, new TestTimeProvider { TestTime = Now }, new NullLogger<ClockServer>());
        target.UpdateUser(IPAddress.Parse("192.168.1.2"), "Stefan", "1.2.3");
        var user = target.ClockUsers.Single(cu => cu.UserName == "Stefan");
        Assert.AreEqual("Stefan", user.UserName);
        Assert.AreEqual("192.168.1.2", user.IPAddress.ToString());
        Assert.AreEqual("1.2.3", user.ClientVersion);
        Assert.AreEqual(Now, user.LastUsedTime);
    }


    [TestMethod]
    public void UpdatesUser()
    {
        var time = new TestTimeProvider { TestTime = Now };
        using var target = new ClockServer(Options, time, new NullLogger<ClockServer>());
        target.UpdateUser(IPAddress.Parse("192.168.1.2"), "Stefan", "1.2.3");
        time.TestTime = Now.AddMinutes(1);
        target.UpdateUser(IPAddress.Parse("192.168.1.2"), "Stefan", "1.2.3");
        Assert.HasCount(1, target.ClockUsers);
        var user = target.ClockUsers.Single(cu => cu.UserName == "Stefan");
        Assert.AreEqual(Now.AddMinutes(1), user.LastUsedTime);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    public void RequestWithoutClientVersionKeepsKnownClientVersion(string? clientVersion)
    {
        using var target = new ClockServer(Options, new TestTimeProvider(), new NullLogger<ClockServer>());
        target.UpdateUser(IPAddress.Parse("192.168.1.2"), "Stefan", "1.2.3");

        target.UpdateUser(IPAddress.Parse("192.168.1.2"), "Stefan", clientVersion);

        Assert.AreEqual("1.2.3", target.ClockUsers.Single().ClientVersion);
    }

    [TestMethod]
    public void RequestWithClientVersionUpdatesClientVersion()
    {
        using var target = new ClockServer(Options, new TestTimeProvider(), new NullLogger<ClockServer>());
        target.UpdateUser(IPAddress.Parse("192.168.1.2"), "Stefan", "1.2.3");

        target.UpdateUser(IPAddress.Parse("192.168.1.2"), "Stefan", "1.2.4");

        Assert.AreEqual("1.2.4", target.ClockUsers.Single().ClientVersion);
    }

    [TestMethod]
    public void UpdatesUnknownUser()
    {
        var time = new TestTimeProvider { TestTime = Now };
        using var target = new ClockServer(Options, time, new NullLogger<ClockServer>());
        target.UpdateUser(IPAddress.Parse("192.168.1.2"), ClockSettings.UnknownUserName, "1.2.3");
        time.TestTime = Now.AddMinutes(1);
        target.UpdateUser(IPAddress.Parse("192.168.1.2"), "Stefan", "1.2.3");
        Assert.HasCount(1, target.ClockUsers);
        var user = target.ClockUsers.Single(cu => cu.UserName == "Stefan");
        Assert.AreEqual(Now.AddMinutes(1), user.LastUsedTime);
    }

    [TestMethod]
    public void InactiveUsersAreRemovedAfterAnHour()
    {
        var time = new TestTimeProvider { TestTime = Now };
        using var target = new ClockServer(Options, time, new NullLogger<ClockServer>());
        target.UpdateUser(IPAddress.Parse("192.168.1.2"), "Stefan", "1.2.3");

        time.TestTime = Now.AddMinutes(61);
        target.RemoveInactiveUsers(TimeSpan.FromMinutes(60));

        Assert.IsEmpty(target.ClockUsers);
    }

    [TestMethod]
    public void GameRealEndTimeWithoutPause()
    {
        var options = Microsoft.Extensions.Options.Options.Create(new ClockServerOptions
        {
            StartTime = TimeSpan.FromHours(8),
            Duration = TimeSpan.FromHours(10),
            Speed = 6
        }); ;
        using var target = new ClockServer(options, new TestTimeProvider { TestTime = DateTimeOffset.Parse("2022-12-01 13:00:00", CultureInfo.InvariantCulture) }, new NullLogger<ClockServer>());
        Assert.AreEqual(new TimeSpan(4, 15, 40, 0), target.RealEndAndDayTimeWithPause);     
    }

    [TestMethod]
    public void GameRealEndTimeWithPause()
    {
        var options = Microsoft.Extensions.Options.Options.Create(new ClockServerOptions
        {
            StartTime = TimeSpan.FromHours(8),
            Duration = TimeSpan.FromHours(10),
            Speed = 6
        }); ;
        using var target = new ClockServer(options, new TestTimeProvider { TestTime = DateTimeOffset.Parse("2022-12-01 13:00:00", CultureInfo.InvariantCulture) }, new NullLogger<ClockServer>());
        var settings = target.Settings.AsApiContract();
        settings.PauseTime = "13:30";
        settings.ExpectedResumeTime = "13:45";
        target.UpdateSettings(IPAddress.Loopback, "Stefan", ClockSettings.DemoClockPassword, settings.AsSettings());
        Assert.AreEqual(TimeSpan.FromMinutes(15), target.PauseDuration);
        Assert.AreEqual(new TimeSpan(4, 15, 55, 0), target.RealEndAndDayTimeWithPause);
    }

    [TestMethod]
    public void GameRealEndTimeWithPauseStartingAfterGameEnd()
    {
        var options = Microsoft.Extensions.Options.Options.Create(new ClockServerOptions
        {
            StartTime = TimeSpan.FromHours(8),
            Duration = TimeSpan.FromHours(10),
            Speed = 6
        }); ;
        using var target = new ClockServer(options, new TestTimeProvider { TestTime = DateTimeOffset.Parse("2022-12-01 13:00:00", CultureInfo.InvariantCulture) }, new NullLogger<ClockServer>());
        var settings = target.Settings.AsApiContract();
        settings.PauseTime = "16:00";
        settings.ExpectedResumeTime = "16:15";
        target.UpdateSettings(IPAddress.Loopback, "Stefan", ClockSettings.DemoClockPassword, settings.AsSettings());
        Assert.AreEqual(TimeSpan.FromMinutes(15), target.PauseDuration );
        Assert.AreEqual( new TimeSpan(4, 15, 40, 0), target.RealEndAndDayTimeWithPause);
    }

}
