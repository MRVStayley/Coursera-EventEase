using EventEase.Models;

namespace EventEase.Services;

public class EventService
{
    private static readonly string[] EventNames =
    {
        "Tech Conference",
        "AI Workshop",
        "Career Fair",
        "Web Development Summit",
        "Startup Networking Night",
        "Cloud Computing Forum",
        "Cybersecurity Seminar",
        "Design Thinking Workshop",
        "Data Science Conference",
        "Product Management Meetup",
        "Mobile App Development Day",
        "Future of Finance Expo",
        "Digital Marketing Forum",
        "Green Technology Summit",
        "Entrepreneurship Workshop",
        "Women in Technology Conference",
        "Game Development Expo",
        "Robotics and Automation Fair",
        "Healthcare Innovation Forum",
        "E-commerce Strategy Summit",
        "Open Source Community Day",
        "UX Research Workshop",
        "Machine Learning Symposium",
        "Creative Industries Meetup",
        "Renewable Energy Conference",
        "Leadership Skills Workshop",
        "Software Testing Conference",
        "Virtual Reality Expo",
        "Technology Careers Panel",
        "Innovation and Ideas Forum"
    };

    private static readonly string[] Locations =
    {
        "London",
        "Bristol",
        "Manchester",
        "Edinburgh",
        "Birmingham",
        "Cardiff"
    };

    public Task<IReadOnlyList<Event>> GetEventsAsync()
    {
        IReadOnlyList<Event> events = Enumerable.Range(1, EventNames.Length)
            .Select(index => new Event
            {
                Id = index,
                Name = EventNames[index - 1],
                Date = new DateTime(2027, 6, 1).AddDays(index - 1),
                Location = Locations[(index - 1) % Locations.Length]
            })
            .ToList();

        return Task.FromResult(events);
    }
}
