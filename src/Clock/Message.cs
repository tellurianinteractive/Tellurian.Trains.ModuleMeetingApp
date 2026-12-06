namespace Tellurian.Trains.MeetingApp.Clocks;

public sealed class Message
{
    public string DefaultText { get; set; } = string.Empty;

    public override string ToString() => DefaultText;
}
