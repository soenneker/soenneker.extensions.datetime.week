using System.Diagnostics.Contracts;
using System.Globalization;
using System;

namespace Soenneker.Extensions.DateTime.Week;

/// <summary>
/// Provides extension methods for <see cref="System.DateTime"/> to perform operations based on week intervals.
/// </summary>
public static class DateTimeWeekExtension
{
    /// <summary>
    /// Adjusts the specified DateTime to the start of the current week.
    /// </summary>
    /// <param name="datetime">The DateTime instance to be adjusted.</param>
    /// <returns>A new DateTime instance set to the first moment (00:00:00) of the week of the original DateTime.</returns>
    /// <remarks>
    /// Weeks begin on Monday.
    /// </remarks>
    [Pure]
    public static System.DateTime ToStartOfWeek(this System.DateTime datetime)
    {
        // Tick zero is Monday at midnight.
        const long ticksPerWeek = 7 * TimeSpan.TicksPerDay;
        return new System.DateTime(datetime.Ticks - datetime.Ticks % ticksPerWeek, datetime.Kind);
    }

    /// <summary>
    /// Adjusts the specified DateTime to the end of the current week.
    /// </summary>
    /// <param name="datetime">The DateTime instance to be adjusted.</param>
    /// <returns>A new DateTime instance set to the last moment (23:59:59.9999999) of the week of the original DateTime.</returns>
    /// <remarks>
    /// The end of the week is one tick before the start of the following week.
    /// </remarks>
    [Pure]
    public static System.DateTime ToEndOfWeek(this System.DateTime datetime)
    {
        return datetime.ToStartOfWeek().AddDays(7).AddTicks(-1);
    }

    /// <summary>
    /// Adjusts the specified DateTime to the start of the next week, represented in UTC.
    /// </summary>
    /// <param name="datetime">The DateTime instance to be adjusted.</param>
    /// <returns>A new DateTime instance set to the first moment of the next week.</returns>
    /// <remarks>
    /// The method calculates the start of the next week without performing any timezone conversion.
    /// </remarks>
    [Pure]
    public static System.DateTime ToStartOfNextWeek(this System.DateTime datetime)
    {
        return datetime.ToStartOfWeek().AddDays(7);
    }

    /// <summary>
    /// Adjusts the specified DateTime to the start of the previous week.
    /// </summary>
    /// <param name="datetime">The DateTime instance to be adjusted.</param>
    /// <returns>A new DateTime instance set to the first moment of the previous week.</returns>
    /// <remarks>
    /// This method calculates the start of the previous week without adjusting for timezone differences.
    /// </remarks>
    [Pure]
    public static System.DateTime ToStartOfPreviousWeek(this System.DateTime datetime)
    {
        return datetime.ToStartOfWeek().AddDays(-7);
    }

    /// <summary>
    /// Adjusts the specified DateTime to the end of the next week.
    /// </summary>
    /// <param name="datetime">The DateTime instance to be adjusted.</param>
    /// <returns>A new DateTime instance set to the last moment of the week following the current week.</returns>
    /// <remarks>
    /// This method subtracts 7 days from the current end of the week to find the end of the previous week.
    /// </remarks>
    [Pure]
    public static System.DateTime ToEndOfNextWeek(this System.DateTime datetime)
    {
        return datetime.ToEndOfWeek().AddDays(7);
    }

    /// <summary>
    /// Adjusts the specified DateTime to the end of the previous week.
    /// </summary>
    /// <param name="datetime">The DateTime instance to be adjusted.</param>
    /// <returns>A new DateTime instance set to the last moment of the week preceding the current week.</returns>
    /// <remarks>
    /// This method finds the end of the current week and then subtracts 7 days to align with the end of the previous week.
    /// </remarks>
    [Pure]
    public static System.DateTime ToEndOfPreviousWeek(this System.DateTime datetime)
    {
        return datetime.ToEndOfWeek().AddDays(-7);
    }

    /// <summary>
    /// Converts the specified UTC DateTime to a specific timezone, adjusts it to the start of the current week in that timezone, and then converts it back to UTC.
    /// </summary>
    /// <param name="utcNow">The current UTC DateTime.</param>
    /// <param name="tzInfo">The timezone to consider for the conversion.</param>
    /// <returns>A new DateTime instance in UTC, representing the start of the current week in the specified timezone.</returns>
    /// <remarks>
    /// This method is useful for aligning dates with the beginning of the week in different timezones.
    /// </remarks>
    [Pure]
    public static System.DateTime ToStartOfTzWeek(this System.DateTime utcNow, System.TimeZoneInfo tzInfo)
    {
        return GetStartOfTzWeek(utcNow, tzInfo, 0);
    }

    /// <summary>
    /// Converts the specified UTC DateTime to a specific timezone, adjusts it to the start of the next week in that timezone, and then converts it back to UTC.
    /// </summary>
    /// <param name="utcNow">The current UTC DateTime.</param>
    /// <param name="tzInfo">The timezone to consider for the conversion.</param>
    /// <returns>A new DateTime instance in UTC, representing the start of the next week in the specified timezone.</returns>
    /// <remarks>
    /// This method facilitates scheduling and time-based operations that require alignment with week boundaries across different timezones.
    /// </remarks>
    [Pure]
    public static System.DateTime ToStartOfNextTzWeek(this System.DateTime utcNow, System.TimeZoneInfo tzInfo)
    {
        return GetStartOfTzWeek(utcNow, tzInfo, 1);
    }

    /// <summary>
    /// Adjusts the specified UTC DateTime to the start of the previous week according to a specific timezone, and represents the result in UTC.
    /// </summary>
    /// <param name="utcNow">The current UTC DateTime.</param>
    /// <param name="tzInfo">The timezone to consider for the adjustment.</param>
    /// <returns>A new DateTime instance in UTC, representing the start of the week preceding the current week in the specified timezone.</returns>
    /// <remarks>
    /// This method calculates the start of the previous week by subtracting 7 days from the start of the current timezone-adjusted week.
    /// </remarks>
    [Pure]
    public static System.DateTime ToStartOfPreviousTzWeek(this System.DateTime utcNow, System.TimeZoneInfo tzInfo)
    {
        return GetStartOfTzWeek(utcNow, tzInfo, -1);
    }

    /// <summary>
    /// Adjusts the specified UTC DateTime to the very last moment of the current week according to a specific timezone, and represents the result in UTC.
    /// </summary>
    /// <param name="utcNow">The current UTC DateTime.</param>
    /// <param name="tzInfo">The timezone to consider for the adjustment.</param>
    /// <returns>A new DateTime instance in UTC, representing the last moment of the current week in the specified timezone.</returns>
    /// <remarks>
    /// This method finds the start of the next week in the specified timezone and subtracts one tick to align with the very end of the current week.
    /// </remarks>
    [Pure]
    public static System.DateTime ToEndOfTzWeek(this System.DateTime utcNow, System.TimeZoneInfo tzInfo)
    {
        return GetStartOfTzWeek(utcNow, tzInfo, 1).AddTicks(-1);
    }

    /// <summary>
    /// Adjusts the specified UTC DateTime to the very last moment of the previous week according to a specific timezone, then converts it back to UTC.
    /// </summary>
    /// <param name="utcNow">The current UTC DateTime.</param>
    /// <param name="tzInfo">The target timezone information.</param>
    /// <returns>A DateTime instance in UTC, representing the last moment of the previous week in the specified timezone.</returns>
    [Pure]
    public static System.DateTime ToEndOfPreviousTzWeek(this System.DateTime utcNow, System.TimeZoneInfo tzInfo)
    {
        return GetStartOfTzWeek(utcNow, tzInfo, 0).AddTicks(-1);
    }

    /// <summary>
    /// Adjusts the specified UTC DateTime to the very last moment of the next week according to a specific timezone, then converts it back to UTC.
    /// </summary>
    /// <param name="utcNow">The current UTC DateTime.</param>
    /// <param name="tzInfo">The target timezone information.</param>
    /// <returns>A DateTime instance in UTC, representing the last moment of the next week in the specified timezone.</returns>
    [Pure]
    public static System.DateTime ToEndOfNextTzWeek(this System.DateTime utcNow, System.TimeZoneInfo tzInfo)
    {
        return GetStartOfTzWeek(utcNow, tzInfo, 2).AddTicks(-1);
    }

    /// <summary>
    /// Converts the specified UTC DateTime to a given timezone and returns the ISO week number of that DateTime.
    /// </summary>
    /// <param name="utcNow">The current UTC DateTime.</param>
    /// <param name="tzInfo">The timezone to convert the DateTime into.</param>
    /// <returns>The ISO week number in the specified timezone.</returns>
    [Pure]
    public static int ToTzWeekNumber(this System.DateTime utcNow, System.TimeZoneInfo tzInfo)
    {
        System.DateTime eastern = utcNow.ToTz(tzInfo);
        int result = ToUtcWeekNumber(eastern);
        return result;
    }

    /// <summary>
    /// Returns the ISO week number of the specified DateTime, considered to be in UTC.
    /// </summary>
    /// <param name="dateTime">The DateTime to calculate the week number for.</param>
    /// <returns>The ISO week number for the given DateTime.</returns>
    [Pure]
    public static int ToUtcWeekNumber(this System.DateTime dateTime)
    {
        return ISOWeek.GetWeekOfYear(dateTime);
    }

    private static System.DateTime GetStartOfTzWeek(System.DateTime utc, System.TimeZoneInfo timeZoneInfo, int weekOffset)
    {
        System.DateTime utcInstant = utc.Kind == System.DateTimeKind.Utc
            ? utc
            : System.DateTime.SpecifyKind(utc, System.DateTimeKind.Utc);
        if (ReferenceEquals(timeZoneInfo, System.TimeZoneInfo.Utc))
            return utcInstant.ToStartOfWeek().AddDays(weekOffset * 7);

        System.DateTime local = System.TimeZoneInfo.ConvertTimeFromUtc(utcInstant, timeZoneInfo);
        int daysSinceMonday = ((int)local.DayOfWeek - (int)System.DayOfWeek.Monday + 7) % 7;
        System.DateTime boundary = local.Date.AddDays(-daysSinceMonday + weekOffset * 7);

        // A Local DateTime can carry a hidden ambiguous-hour flag that ticks alone cannot represent.
        if (boundary.Kind == System.DateTimeKind.Local)
            return ResolveUncached(boundary, timeZoneInfo);

        ref var cache = ref _lastBoundary;
        bool sameZone = ReferenceEquals(cache.Zone, timeZoneInfo);
        if (sameZone)
        {
            if (cache.Local == boundary)
                return cache.Utc;
            if (cache.PreviousLocal == boundary)
                return cache.PreviousUtc;
        }

        System.DateTime resolved = ResolveUncached(boundary, timeZoneInfo);
        cache = sameZone
            ? (timeZoneInfo, boundary, resolved, cache.Local, cache.Utc)
            : (timeZoneInfo, boundary, resolved, boundary, resolved);
        return resolved;
    }

    // Keep both ends of a range on this thread. Changing zones replaces both entries.
    [System.ThreadStatic]
    private static (System.TimeZoneInfo? Zone, System.DateTime Local, System.DateTime Utc, System.DateTime PreviousLocal, System.DateTime PreviousUtc) _lastBoundary;

    private static System.DateTime ResolveUncached(System.DateTime boundary, System.TimeZoneInfo timeZoneInfo)
    {
        while (timeZoneInfo.IsInvalidTime(boundary))
            boundary = boundary.AddMinutes(1);

        if (timeZoneInfo.IsAmbiguousTime(boundary))
        {
            System.TimeSpan[] offsets = timeZoneInfo.GetAmbiguousTimeOffsets(boundary);
            System.TimeSpan chosenOffset = offsets[0] >= offsets[1] ? offsets[0] : offsets[1];
            return System.DateTime.SpecifyKind(boundary - chosenOffset, System.DateTimeKind.Utc);
        }

        return System.TimeZoneInfo.ConvertTimeToUtc(boundary, timeZoneInfo);
    }
}
