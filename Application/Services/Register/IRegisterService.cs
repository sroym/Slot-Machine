namespace Application.Services.Register;

public interface IRegisterService
{
    RegisterResponse Register(string? username, string? password);
}

public record RegisterResponse(string Name, int UserMoney);
