namespace LGC.PTI.Common.Infrastructure.ExternalApi.Dtos;

public sealed class EmployeeInDto : EmployeeBaseDto
{
    [JsonProperty(
        Required = Required.AllowNull,
        NullValueHandling = NullValueHandling.Include)]
    public new string? EmployeeNumber
    {
        get => base.EmployeeNumber;
        set => base.EmployeeNumber = value;
    }

    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
    public bool Active { get; set; }

    /// <summary>
    /// PTI GraphQL PIN for comparing updates without losing leading zeroes.
    /// This read-only projection is never serialized to legacy REST JSON or logged.
    /// If the PIN is unavailable, a no-op update cannot be established safely.
    /// </summary>
    [JsonIgnore]
    public string Pin { get; set; }

    /// <summary>PTI GraphQL deletion state; null means unknown.</summary>
    [JsonIgnore]
    public bool? Deleted { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    [JsonProperty(Required = Required.Always)]
    public Language Language { get; set; }
}