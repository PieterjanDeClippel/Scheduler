using System.Diagnostics;

var events = new SchedulerEvent[]
{
    new("Event 1", new DateTime(2026, 1, 1, 6, 0, 0), new DateTime(2026, 1, 1, 8, 0, 0)),
    new("Event 2", new DateTime(2026, 1, 1, 8, 0, 0), new DateTime(2026, 1, 1, 10, 0, 0)),
    new("Event 3", new DateTime(2026, 1, 1, 7, 0, 0), new DateTime(2026, 1, 1, 10, 0, 0)),
    new("Event 4", new DateTime(2026, 1, 1, 9, 0, 0), new DateTime(2026, 1, 1, 11, 0, 0)),
};

var uniqueTimestamps = GetTimestamps(events);
Debugger.Break();




IEnumerable<DateTime> GetTimestamps(IEnumerable<SchedulerEvent> events)
    => events.SelectMany(ev => new[] { ev.Start, ev.End }).Distinct().Order();


public record SchedulerEvent(string Name, DateTime Start, DateTime End);