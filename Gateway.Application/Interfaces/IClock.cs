namespace Gateway.Application.Interfaces;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
