using System.Text.Json;
using Domain.Entities;
using Domain.Events;
using EventStore.Client;

namespace Adapters.Persistence.EventStoreV2;

public class BookOrderRepository
{
    private const string StreamBaseName = "bookOrders";
    
    public void Store(BookOrder bookOrder)
    {
        using EventStoreClient client = CreateClient();

        IReadOnlyCollection<IEvent> events = bookOrder.DequeueAllEvents();

        foreach (var ev in events)
        {
            string eventType = ev.GetEventType();
            EventData eventData = GetEventDataFor(ev, eventType);

            client.AppendToStreamAsync(
                "some-stream",
                StreamState.Any,
                new[] { eventData },
                cancellationToken: CancellationToken.None
            ).GetAwaiter().GetResult();
        }

    }

    private static EventStoreClient CreateClient()
    {
        const string connectionString = "esdb://admin:changeit@localhost:2113?tls=false&tlsVerifyCert=false";

        var settings = EventStoreClientSettings.Create(connectionString);

        var client = new EventStoreClient(settings);
        return client;
    }

    private static string GetStreamName(Guid orderId)
    {
        return $"{StreamBaseName}-{orderId}";
    }
    
    public EventData GetEventDataFor<T>(T item, string eventType)
    {
        var eventId = Uuid.NewUuid();
        var eventDataFor = new EventData(eventId, eventType,
            data: JsonSerializer.SerializeToUtf8Bytes(item),
            metadata: JsonSerializer.SerializeToUtf8Bytes(new { }));

        return eventDataFor;
    }

    
    public BookOrder Get(Guid orderId)
    {
        using EventStoreClient client = CreateClient();
        
        var result = client.ReadStreamAsync(
            Direction.Forwards,
            "some-stream",
            StreamPosition.Start,
            cancellationToken: CancellationToken.None
        );

        List<ResolvedEvent> events = result.ToListAsync(CancellationToken.None).GetAwaiter().GetResult();
        
        
        return BookOrder.CreateNew("test", Guid.NewGuid());
    }
}