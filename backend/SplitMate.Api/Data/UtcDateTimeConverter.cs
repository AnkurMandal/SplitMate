using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace SplitMate.Api.Data;

// SQL Server's datetime2 does not remember the time zone. We always save UTC, so mark values as UTC
// when reading them. The JSON then ends in "Z" and the browser can show the correct local time.
public class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value,
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
