namespace Tellurian.Trains.MeetingApp.Contracts;

public sealed record ErrorMessage(HttpStatusCode StatusCode, string DocumentationLink, string ErrorCode, params IReadOnlyList<string> Messages);
