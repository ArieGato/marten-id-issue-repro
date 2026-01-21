using ConsoleApp1;
using JasperFx;
using Marten;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        // This is the absolute, simplest way to integrate Marten into your
        // .NET application with Marten's default configuration
        services
            .AddMarten(options =>
            {
                var connectionString = context.Configuration.GetConnectionString("AccountingConnection")
                                       ?? throw new InvalidOperationException(
                                           "Missing connection string for AccountingConnection");
                options.Connection(connectionString);

                options.AutoCreateSchemaObjects = AutoCreate.All;

                options.Policies.AllDocumentsAreMultiTenanted();

                options.Schema.For<Item>().Duplicate(a => a.Timestamp);
                options.Schema.For<ItemDetails>().Duplicate(a => a.Timestamp).Duplicate(a => a.ItemId);
            })
            .BuildSessionsWith<TenantSessionFactory>(ServiceLifetime.Scoped);

        services.AddScoped<ITenantProvider, FakeTenantProvider>();
        services.AddTransient<IItemsQuery, ItemsQuery>();
    })
    .Build();

await using var scope = host.Services.CreateAsyncScope();

var documentSession = scope.ServiceProvider.GetRequiredService<IDocumentSession>();
documentSession.Store(
    new Item { Code = "Code", Id = "ItemID1" }
);
documentSession.Store(
    new ItemDetails { Id = "SalesItemPriceID1", ItemId = "ItemID1", ItemDetail = "Detail1" },
    new ItemDetails { Id = "SalesItemPriceID2", ItemId = "ItemID1", ItemDetail = "Detail2" }
);
await documentSession.SaveChangesAsync();

var query = scope.ServiceProvider.GetRequiredService<IItemsQuery>();
query.GetItems();
