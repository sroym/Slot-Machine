using Domain;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure;

public class IdentityPasswordHasher : IPasswordHasher
{
    // 微軟的實作要求傳入使用者物件，但計算時不會用到，所以傳固定的空物件。
    private static readonly object UnusedUser = new();

    private readonly PasswordHasher<object> _hasher = new();

    public string Hash(string password)
    {
        return _hasher.HashPassword(UnusedUser, password);
    }

    public bool Verify(string password, string hash)
    {
        try
        {
            // SuccessRehashNeeded 代表密碼正確，只是雜湊用的是較舊的設定。
            return _hasher.VerifyHashedPassword(UnusedUser, hash, password)
                != PasswordVerificationResult.Failed;
        }
        catch (FormatException)
        {
            // 雜湊不是有效的 Base64
            return false;
        }
    }
}
