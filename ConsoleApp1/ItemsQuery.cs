using Marten;

namespace ConsoleApp1;

public interface IItemsQuery
{
    (Item[], Dictionary<string, IList<ItemDetails>>) GetItems();
}

public class ItemsQuery(IDocumentSession documentSession, IQuerySession querySession) : IItemsQuery
{
    private readonly IDocumentSession _documentSession = documentSession;
    private readonly IQuerySession _querySession = querySession;

    public (Item[], Dictionary<string, IList<ItemDetails>>) GetItems()
    {
        var dict = new Dictionary<string, IList<ItemDetails>>();

        // works as expected
        var items = _documentSession
            .Query<Item>()
            .Include(dict).On(c => c.Id, u => u.ItemId)
            .ToArray();

        // throws an exception
        items = _querySession
            .Query<Item>()
            .Include(dict).On(c => c.Id, u => u.ItemId)
            .ToArray();

        return (items, dict);
    }
}
