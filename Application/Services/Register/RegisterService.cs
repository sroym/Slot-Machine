using System.Text.RegularExpressions;
using Application.Exceptions;
using Domain;
using Domain.Gateway;

namespace Application.Services.Register;

public class RegisterService : IRegisterService
{
    private const int InitialBalance = 1000;
    private const int MinPasswordLength = 8;

    // 用 \A 和 \z 比對整個字串。$ 會放過結尾的換行，\w 會接受中文，所以都不用。
    private static readonly Regex UsernamePattern = new(@"\A[A-Za-z0-9_]{3,20}\z");

    private readonly UserRepositoryGateway _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterService(UserRepositoryGateway userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public RegisterResponse Register(string? username, string? password)
    {
        if (username == null || !UsernamePattern.IsMatch(username)) throw new InvalidUsernameException();
        if (password == null || password.Length < MinPasswordLength) throw new InvalidPasswordException();

        // 不先查詢帳號是否存在，重複由資料庫的唯一限制判斷。
        _userRepository.AddUser(username, _passwordHasher.Hash(password), InitialBalance);
        return new RegisterResponse(username, InitialBalance);
    }
}
