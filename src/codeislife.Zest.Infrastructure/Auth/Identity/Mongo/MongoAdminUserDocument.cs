namespace codeislife.Zest.Infrastructure.Auth.Identity.Mongo;

/// <summary>Mongo admin kullanıcı belgesi — Path B (<c>IdentityStore=Mongo</c>).</summary>
public sealed class MongoAdminUserDocument
{
    public string Id { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    /// <summary>Case-insensitive lookup anahtarı (<c>UserName.ToLowerInvariant()</c>).</summary>
    public string UserNameLower { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public List<string> Permissions { get; set; } = [];
    public bool IsEnabled { get; set; } = true;
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
}
