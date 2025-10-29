namespace BlogEngine.Client.Identity;

public sealed class ClaimValue
{
    public required string Type { get; init; }
    public required string Value { get; init; }
}