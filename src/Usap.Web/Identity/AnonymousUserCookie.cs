namespace Usap.Web.Identity;

public static class AnonymousUserCookie
{
    public const string Name = "anon_id";

    public static CookieOptions Options() => new()
    {
        IsEssential = true,
        SameSite = SameSiteMode.None,
        HttpOnly = true,
        Secure = true,
        Expires = DateTimeOffset.UtcNow.AddYears(1)
    };
}
