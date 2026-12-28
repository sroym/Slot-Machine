using System.Text;
using Application.Services.GetUser;
using Domain;
using Domain.Gateway;
using Infrastructure;
using ReDomainAPI.Middlewares;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Application.Services.Login;
using Application.Services.Register;
using Application.Services.Spin;
var builder = WebApplication.CreateBuilder(args);

// 金鑰不寫在程式碼或 appsettings.json，開發時放在 user-secrets。
// 產生和驗證 Token 共用這一把，沒設定就不啟動。
var secretKey = builder.Configuration["JwtSettings:SecretKey"];
if (string.IsNullOrWhiteSpace(secretKey) || Encoding.UTF8.GetByteCount(secretKey) < 32)
{
    throw new InvalidOperationException(
        "缺少 JwtSettings:SecretKey，或長度不足 32 bytes。請用 dotnet user-secrets 設定後再啟動。");
}

builder.Services.AddControllers();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey)),
            ValidateIssuer = false,
            ValidateAudience = false,
        };
    });
builder.Services.AddOpenApi();


builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ILoginApplicationService, LoginApplicationService>();
builder.Services.AddScoped<IRegisterService, RegisterService>();
builder.Services.AddSingleton<IPasswordHasher, IdentityPasswordHasher>();
builder.Services.AddScoped<ISpinService, SpinService>();
builder.Services.AddScoped<ISlotMachine>(_ => new SlotMachine(
    new List<List<string>>()
    {
        new List<string>() { "J", "$", "K", "$", "Q", "$" },
        new List<string>() { "J", "$", "K", "$", "Q", "$" },
        new List<string>() { "J", "$", "K", "$", "Q", "$" },
        new List<string>() { "J", "$", "K", "$", "Q", "$" },
        new List<string>() { "J", "$", "K", "$", "Q", "$" },
    },
    new RandomNumberGenerator(6),
    new PayTable()
));

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<UserRepositoryGateway>(_ => new SqlUserRepository(
    builder.Configuration.GetConnectionString("SlotMachine")
    ?? throw new InvalidOperationException("缺少 ConnectionStrings:SlotMachine。")));
builder.Services.AddScoped<IGetUserService, GetUserService>();

builder.Services.AddSingleton<IJwtService>(new JwtService(secretKey));


builder.Services.AddSingleton<User>(_ =>
{
    var user = new User("Roy");
    user.SetBet(1000);
    return user;
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

var app = builder.Build();

// 開發環境啟動時自動更新資料庫結構，失敗就不啟動。
if (app.Environment.IsDevelopment())
{
    var connectionString = app.Configuration.GetConnectionString("SlotMachine");
    if (string.IsNullOrWhiteSpace(connectionString))
    {
        throw new InvalidOperationException(
            "缺少 ConnectionStrings:SlotMachine。請用 dotnet user-secrets 設定後再啟動。");
    }

    DatabaseMigrator.Migrate(connectionString);
}


app.UseSwagger();
app.UseSwaggerUI();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("AllowAngular");

app.UseAuthentication();

app.UseAuthorization();

app.UseMiddleware<UserMiddleware>();

app.MapControllers();

app.Run();