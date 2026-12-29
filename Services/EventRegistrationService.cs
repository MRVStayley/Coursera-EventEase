using EventEase.Models;

namespace EventEase.Services;

public class EventRegistrationService
{
    private readonly Dictionary<string, Dictionary<int, Event>> registrationsByUser =
        new(StringComparer.OrdinalIgnoreCase);

    public bool IsRegistered(string username, int eventId)
    {
        return registrationsByUser.TryGetValue(username, out var registrations)
            && registrations.ContainsKey(eventId);
    }

    public IReadOnlyList<Event> GetRegisteredEvents(string username)
    {
        if (!registrationsByUser.TryGetValue(username, out var registrations))
        {
            return Array.Empty<Event>();
        }

        return registrations.Values
            .OrderBy(evt => evt.Date)
            .ToList();
    }

    public void RegisterForEvent(string username, Event evt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentNullException.ThrowIfNull(evt);

        if (!registrationsByUser.TryGetValue(username, out var registrations))
        {
            registrations = new Dictionary<int, Event>();
            registrationsByUser.Add(username, registrations);
        }

        registrations[evt.Id] = evt;
    }

    public void CancelBooking(string username, int eventId)
    {
        if (registrationsByUser.TryGetValue(username, out var registrations))
        {
            registrations.Remove(eventId);
        }
    }
}
