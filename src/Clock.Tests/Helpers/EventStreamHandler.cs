namespace Tellurian.Trains.MeetingApp.Clocks.Tests.Helpers;

/// <summary>
/// Answers every request with <see cref="Stream"/> as a text/event-stream response, or with
/// <see cref="StatusCode"/> when it is not OK. Records the last request.
/// </summary>
internal sealed class EventStreamHandler : HttpMessageHandler
{
    public ChunkedStream Stream { get; } = new();
    public HttpStatusCode StatusCode { get; init; } = HttpStatusCode.OK;
    public HttpRequestMessage? LastRequest { get; private set; }

    public HttpClient CreateClient() => new(this) { BaseAddress = new Uri("https://fastclock.test/") };

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        LastRequest = request;
        var response = new HttpResponseMessage(StatusCode);
        if (StatusCode == HttpStatusCode.OK)
        {
            response.Content = new StreamContent(Stream);
            response.Content.Headers.ContentType = new("text/event-stream");
        }
        return Task.FromResult(response);
    }
}
