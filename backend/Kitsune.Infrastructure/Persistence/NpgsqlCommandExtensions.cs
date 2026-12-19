using System.Data.Common;
using Npgsql;
using NpgsqlTypes;

namespace Kitsune.Infrastructure.Persistence;

public static class NpgsqlCommandExtensions
{
    public static NpgsqlParameter AddTypedParameter(
        this NpgsqlCommand command,
        string name,
        NpgsqlDbType dbType,
        object? value)
    {
        var parameter = new NpgsqlParameter(name, dbType)
        {
            Value = value ?? DBNull.Value
        };
        command.Parameters.Add(parameter);
        return parameter;
    }

    public static NpgsqlCommand WithNullableText(this NpgsqlCommand command, string name, string? value)
    {
        command.AddTypedParameter(name, NpgsqlDbType.Text, value);
        return command;
    }

    public static NpgsqlCommand WithNullableInt(this NpgsqlCommand command, string name, int? value)
    {
        command.AddTypedParameter(name, NpgsqlDbType.Integer, value);
        return command;
    }

    public static NpgsqlCommand WithNullableBigInt(this NpgsqlCommand command, string name, long? value)
    {
        command.AddTypedParameter(name, NpgsqlDbType.Bigint, value);
        return command;
    }

    public static NpgsqlCommand WithNullableBool(this NpgsqlCommand command, string name, bool? value)
    {
        command.AddTypedParameter(name, NpgsqlDbType.Boolean, value);
        return command;
    }

    public static NpgsqlCommand WithNullableJsonb(this NpgsqlCommand command, string name, string? jsonValue)
    {
        command.AddTypedParameter(name, NpgsqlDbType.Jsonb, jsonValue);
        return command;
    }

    public static NpgsqlCommand WithTimestampUtc(this NpgsqlCommand command, string name, DateTime? value)
    {
        var normalized = value.HasValue
            ? DateTime.SpecifyKind(value.Value.ToUniversalTime(), DateTimeKind.Unspecified)
            : (object?)null;
        command.AddTypedParameter(name, NpgsqlDbType.Timestamp, normalized);
        return command;
    }

    public static NpgsqlCommand WithTimestamptzUtc(this NpgsqlCommand command, string name, DateTimeOffset? value)
    {
        command.AddTypedParameter(name, NpgsqlDbType.TimestampTz, value?.ToUniversalTime());
        return command;
    }

    public static NpgsqlCommand WithNumeric(this NpgsqlCommand command, string name, decimal value)
    {
        command.AddTypedParameter(name, NpgsqlDbType.Numeric, value);
        return command;
    }

    public static NpgsqlCommand WithDouble(this NpgsqlCommand command, string name, double value)
    {
        command.AddTypedParameter(name, NpgsqlDbType.Double, value);
        return command;
    }

    public static NpgsqlCommand WithUuid(this NpgsqlCommand command, string name, Guid value)
    {
        command.AddTypedParameter(name, NpgsqlDbType.Uuid, value);
        return command;
    }

    public static NpgsqlCommand WithIntArray(this NpgsqlCommand command, string name, int[] values)
    {
        command.AddTypedParameter(name, NpgsqlDbType.Array | NpgsqlDbType.Integer, values);
        return command;
    }

    public static NpgsqlCommand WithBigIntArray(this NpgsqlCommand command, string name, long[] values)
    {
        command.AddTypedParameter(name, NpgsqlDbType.Array | NpgsqlDbType.Bigint, values);
        return command;
    }

    public static NpgsqlCommand WithTextArray(this NpgsqlCommand command, string name, string[] values)
    {
        command.AddTypedParameter(name, NpgsqlDbType.Array | NpgsqlDbType.Text, values);
        return command;
    }

    public static string? GetNullableString(this DbDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

    public static int? GetNullableInt32(this DbDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetInt32(ordinal);

    public static long? GetNullableInt64(this DbDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetInt64(ordinal);

    public static DateTime? GetNullableDateTime(this DbDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetDateTime(ordinal);

    public static DateTimeOffset? GetNullableDateTimeOffset(this DbDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<DateTimeOffset>(ordinal);
}
