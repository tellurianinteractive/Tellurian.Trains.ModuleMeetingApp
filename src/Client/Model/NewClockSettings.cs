namespace Tellurian.Trains.MeetingApp.Client.Model;

public static class NewClockSettings
{
    private const string NameDigits = "0123456789";
    private const string PasswordCharacters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ123456789";
    private const int NameDigitCount = 3;
    private const int AdministratorPasswordLength = 8;
    private const int UserPasswordLength = 4;
    private const string StartTime = "06:00";

    /// <summary>
    /// Settings for a new clock: a name made unique with random digits, and generated passwords.
    /// </summary>
    /// <param name="namePrefix">The start of the clock name, the translated word for clock.</param>
    public static ClockSettings Create(string namePrefix) => new()
    {
        Name = namePrefix + NameDigits.Random(NameDigitCount),
        AdministratorPassword = PasswordCharacters.Random(AdministratorPasswordLength),
        UserPassword = PasswordCharacters.Random(UserPasswordLength),
        StartTime = StartTime,
    };
}
