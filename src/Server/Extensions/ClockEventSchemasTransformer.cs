﻿using System.Text.Json.Nodes;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Tellurian.Trains.MeetingApp.Server.Extensions;

// Event schemas are named after their types, with descriptions that start with the SSE event name. The generator's
// discriminator for the polymorphic ClockEvent is removed: the event data has no type property, the SSE event name
// tells which event it is.
internal sealed class ClockEventSchemasTransformer : IOpenApiDocumentTransformer
{
#if NET11_0_OR_GREATER
    private const string EventStreamMediaType = "text/event-stream";
    private const string EventsPath = "/api/clocks/{clock}/events";
#endif

    private static readonly (Type Type, string EventName)[] Events =
    [
        (typeof(ClockConnectedEvent), ClockEventNames.Connected),
        (typeof(ClockConfigurationEvent), ClockEventNames.Configuration),
        (typeof(ClockStateEvent), ClockEventNames.State),
        (typeof(ClockTimeEvent), ClockEventNames.Time),
        (typeof(ClockMessageEvent), ClockEventNames.Message),
        (typeof(ClockHeartbeatEvent), ClockEventNames.Heartbeat),
    ];

    public async Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        foreach (var (type, eventName) in Events)
        {
            var schema = await context.GetOrCreateSchemaAsync(type, null, cancellationToken);
            schema.Description = $"Data of the SSE event '{eventName}'. {schema.Description}".TrimEnd();
            document.AddComponent(type.Name, schema);
        }
        ReferToEventSchemas(document);
        ListEventNames(document);
    }

    private static void ReferToEventSchemas(OpenApiDocument document)
    {
        var schemas = document.Components?.Schemas;
        if (schemas is null || !schemas.TryGetValue(nameof(ClockEvent), out var found) || found is not OpenApiSchema clockEvent) return;
        clockEvent.Discriminator = null;
        clockEvent.Type = null;
        clockEvent.AnyOf = null;
        clockEvent.OneOf = [.. Events.Select(e => new OpenApiSchemaReference(e.Type.Name, document))];
        foreach (var generated in schemas.Keys.Where(k => k.StartsWith(nameof(ClockEvent), StringComparison.Ordinal) && k != nameof(ClockEvent)).ToList())
        {
            schemas.Remove(generated);
        }
    }

    private static void ListEventNames(OpenApiDocument document)
    {
#if NET11_0_OR_GREATER
        if (document.Paths.TryGetValue(EventsPath, out var path) &&
            path.Operations?.TryGetValue(HttpMethod.Get, out var operation) == true &&
            operation.Responses?.TryGetValue("200", out var response) == true &&
            response.Content?.TryGetValue(EventStreamMediaType, out var content) == true &&
            content.ItemSchema?.Properties?.TryGetValue("event", out var eventField) == true &&
            eventField is OpenApiSchema eventSchema)
        {
            eventSchema.Enum = [.. Events.Select(e => (JsonNode)JsonValue.Create(e.EventName))];
        }
#else
        // The OpenAPI library of .NET 10, used by the Linux servers, has no ItemSchema, so the event names are not listed.
        _ = document;
#endif
    }
}
