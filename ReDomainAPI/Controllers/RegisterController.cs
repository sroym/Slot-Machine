using Application.Exceptions;
using Application.Services.Register;
using Domain;
using Microsoft.AspNetCore.Mvc;

namespace ReDomainAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class RegisterController : ControllerBase
{
    private readonly IRegisterService _registerService;
    private readonly ILogger<RegisterController> _logger;

    public RegisterController(IRegisterService registerService, ILogger<RegisterController> logger)
    {
        _registerService = registerService;
        _logger = logger;
    }

    [HttpPost]
    public IActionResult Register([FromBody] RegisterRequest request)
    {
        try
        {
            var response = _registerService.Register(request.Username, request.Password);
            return StatusCode(StatusCodes.Status201Created, response);
        }
        catch (InvalidUsernameException)
        {
            return BadRequest("帳號必須是 3 到 20 個字，只能使用英文、數字和底線");
        }
        catch (InvalidPasswordException)
        {
            return BadRequest("密碼至少要 8 個字元");
        }
        catch (DuplicateUsernameException)
        {
            return Conflict("帳號已存在");
        }
        catch (Exception e)
        {
            _logger.LogError(e, "註冊時發生未預期的錯誤");
            return StatusCode(StatusCodes.Status500InternalServerError, "註冊失敗，請稍後再試");
        }
    }

    // 允許 null，缺少欄位時才會回傳上面的中文說明，而不是框架預設的錯誤格式。
    public class RegisterRequest
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
    }
}
