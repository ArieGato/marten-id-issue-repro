using Marten;

namespace ConsoleApp1;

public class TenantSessionFactory(IDocumentStore store, ITenantProvider tenantProvider) : ISessionFactory
{
    private readonly IDocumentStore _store = store;
    private readonly ITenantProvider _tenantProvider = tenantProvider;

    public IQuerySession QuerySession()
    {
        string tenantId = _tenantProvider.GetCurrentTenant().TenantId.ToString();

        return _store.QuerySession(tenantId);
    }

    public IDocumentSession OpenSession()
    {
        string tenantId = _tenantProvider.GetCurrentTenant().TenantId.ToString();

        return _store.LightweightSession(tenantId);
    }
}
