using codeislife.Zest.Infrastructure.Persistence.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

namespace codeislife.Zest.Infrastructure.Persistence.Mongo;

/// <summary>Mongo CMS database — EF <see cref="ZestDbContext"/> kullanılmaz.</summary>
public sealed class ZestMongoContext
{
    private static int _serializersRegistered;

    public ZestMongoContext(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        EnsureSerializers();

        var url = MongoUrl.Create(connectionString);
        var dbName = string.IsNullOrWhiteSpace(url.DatabaseName) ? "zest" : url.DatabaseName;
        var client = new MongoClient(url);
        Database = client.GetDatabase(dbName);
    }

    public IMongoDatabase Database { get; }

    public IMongoCollection<DynamicPageRecord> Pages => Database.GetCollection<DynamicPageRecord>("pages");
    public IMongoCollection<MediaAssetRecord> MediaAssets => Database.GetCollection<MediaAssetRecord>("mediaAssets");
    public IMongoCollection<FormDefinitionRecord> FormDefinitions => Database.GetCollection<FormDefinitionRecord>("formDefinitions");
    public IMongoCollection<FormSubmissionRecord> FormSubmissions => Database.GetCollection<FormSubmissionRecord>("formSubmissions");
    public IMongoCollection<ContentTypeRecord> ContentTypes => Database.GetCollection<ContentTypeRecord>("contentTypes");
    public IMongoCollection<CatalogEntryRecord> CatalogEntries => Database.GetCollection<CatalogEntryRecord>("catalogEntries");
    public IMongoCollection<PaneAssignmentRecord> PaneAssignments => Database.GetCollection<PaneAssignmentRecord>("paneAssignments");
    public IMongoCollection<ActiveThemeRecord> ActiveThemes => Database.GetCollection<ActiveThemeRecord>("activeThemes");
    public IMongoCollection<SiteSettingsRecord> SiteSettings => Database.GetCollection<SiteSettingsRecord>("siteSettings");
    public IMongoCollection<FormsNotifySettingsRecord> FormsNotifySettings =>
        Database.GetCollection<FormsNotifySettingsRecord>("formsNotifySettings");
    public IMongoCollection<MigrationLedgerRecord> MigrationLedger =>
        Database.GetCollection<MigrationLedgerRecord>("migrationLedger");

    public async Task EnsureIndexesAsync(CancellationToken cancellationToken = default)
    {
        await Pages.Indexes.CreateOneAsync(
            new CreateIndexModel<DynamicPageRecord>(
                Builders<DynamicPageRecord>.IndexKeys.Ascending(x => x.Slug),
                new CreateIndexOptions { Unique = true }),
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await FormDefinitions.Indexes.CreateOneAsync(
            new CreateIndexModel<FormDefinitionRecord>(
                Builders<FormDefinitionRecord>.IndexKeys.Ascending(x => x.Slug),
                new CreateIndexOptions { Unique = true }),
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await ContentTypes.Indexes.CreateOneAsync(
            new CreateIndexModel<ContentTypeRecord>(
                Builders<ContentTypeRecord>.IndexKeys.Ascending(x => x.Alias),
                new CreateIndexOptions { Unique = true }),
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await CatalogEntries.Indexes.CreateOneAsync(
            new CreateIndexModel<CatalogEntryRecord>(
                Builders<CatalogEntryRecord>.IndexKeys
                    .Ascending(x => x.ContentTypeAlias)
                    .Ascending(x => x.Slug),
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
            // already registered
        }

        ConventionRegistry.Register(
            "ZestIgnoreExtra",
            new ConventionPack { new IgnoreExtraElementsConvention(true) },
            _ => true);

        if (!BsonClassMap.IsClassMapRegistered(typeof(PageRevisionRecord)))
        {
            BsonClassMap.RegisterClassMap<PageRevisionRecord>(cm =>
            {
                cm.AutoMap();
                cm.SetIgnoreExtraElements(true);
                cm.UnmapProperty(x => x.Page);
            });
        }
    }
}
