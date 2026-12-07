using BlueContacts.Application.Common;

namespace BlueContacts.Infrastructure.Services;

public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
