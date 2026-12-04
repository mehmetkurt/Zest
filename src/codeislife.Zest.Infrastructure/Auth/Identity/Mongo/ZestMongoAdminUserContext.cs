using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

namespace codeislife.Zest.Infrastructure.Auth.Identity.Mongo;

/// <summary>Mongo admin users DB — CMS <c>ZestMongoContext</c>’ten bağımsız (Path B).</summary>
public sealed class ZestMongoAdminUserContext
{
    private static int _serializersRegistered;

    public ZestMongoAdminUserContext(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        EnsureSerializers();

        var url = MongoUrl.Create(connectionString);
        var dbName = string.IsNullOrWhiteSpace(url.DatabaseName) ? "zest" : url.DatabaseName;
        var client = new MongoClient(url);
        Database = client.GetDatabase(dbName);
    }

    public IMongoDatabase Database { get; }

    public IMongoCollection<MongoAdminUserDocument> Users =>
        Database.GetCollection<MongoAdminUserDocument>("adminUsers");

    public async Task EnsureIndexesAsync(CancellationToken cancellationToken = default)
    {
        await Users.Indexes.CreateOneAsync(
            new CreateIndexModel<MongoAdminUserDocument>(
                Builders<MongoAdminUserDocument>.IndexKeys.Ascending(x => x.UserNameLower),
                new CreateIndexOptions { Unique = true }),
            cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    private static void EnsureSerializers()
    {
        if (Interlocked.Exchange(ref _serializersRegistered, 1) == 1)
            return;

        try
        {
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
        }
        catch (BsonSerializationException)
        {
            // already registered (CMS path)
        }

        ConventionRegistry.Register(
            "ZestIdentityIgnoreExtra",
            new ConventionPack { new IgnoreExtraElementsConvention(true) },
            t => t.Namespace?.StartsWith("codeislife.Zest.Infrastructure.Auth.Identity.Mongo", StringComparison.Ordinal) == true);
    }
}
