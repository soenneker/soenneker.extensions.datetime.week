using System;
using Soenneker.Tests.Unit;
using System.Threading;

namespace Soenneker.Extensions.DateTime.Week.Tests;

public class DateTimeWeekExtensionTests : UnitTest
{
    [Test]
    public async global::System.Threading.Tasks.Task ToStartOfWeek_uses_monday(CancellationToken cancellationToken)
    {
        var sunday = new System.DateTime(2026, 8, 30, 12, 0, 0, DateTimeKind.Utc);

        System.DateTime result = sunday.ToStartOfWeek();

        await Assert.That(result).IsEqualTo(new System.DateTime(2026, 8, 24, 0, 0, 0, DateTimeKind.Utc));
    }

    [Test]
    public async global::System.Threading.Tasks.Task ToUtcWeekNumber_uses_iso_week_year_boundary_rules(CancellationToken cancellationToken)
    {
        var value = new System.DateTime(2018, 12, 31, 0, 0, 0, DateTimeKind.Utc);

        await Assert.That(value.ToUtcWeekNumber()).IsEqualTo(1);
    }

    [Test]
    public async global::System.Threading.Tasks.Task Time_zone_week_end_is_tick_before_next_local_monday(CancellationToken cancellationToken)
    {
        var value = new System.DateTime(2026, 8, 26, 12, 0, 0, DateTimeKind.Utc);

        System.DateTime result = value.ToEndOfTzWeek(TimeZoneInfo.Utc);

        await Assert.That(result).IsEqualTo(new System.DateTime(2026, 8, 31, 0, 0, 0, DateTimeKind.Utc).AddTicks(-1));
    }

    [Test]
    public void Boundary_cache_distinguishes_zones_with_the_same_id()
    {
        var instant = new System.DateTime(2024, 1, 1, 12, 0, 0, System.DateTimeKind.Utc);
        var first = System.TimeZoneInfo.CreateCustomTimeZone("Test", System.TimeSpan.FromHours(1), "Test", "Test");
        var second = System.TimeZoneInfo.CreateCustomTimeZone("Test", System.TimeSpan.FromHours(2), "Test", "Test");

        foreach (var zone in new[] { first, first, second, second, first })
        {
            var result = instant.ToStartOfTzWeek(zone);
            var midnight = new System.DateTime(2024, 1, 1);
            if (result.Ticks != midnight.Ticks - zone.BaseUtcOffset.Ticks || result.Kind != System.DateTimeKind.Utc)
                throw new System.InvalidOperationException("Incorrect UTC boundary for the supplied zone.");
        }
    }
}
