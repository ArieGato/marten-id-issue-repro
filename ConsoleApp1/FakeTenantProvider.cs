namespace ConsoleApp1;

public class FakeTenantProvider : ITenantProvider
{
    internal static Guid TenantId = Guid.Parse("{F1017329-38C9-40F0-8397-5EA875F8284C}");

    public TenantData GetCurrentTenant() => new(TenantId);
}

public interface ITenantProvider
{
    TenantData GetCurrentTenant();
}

public record struct TenantData(Guid TenantId);
