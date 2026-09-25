using System.Text;
using Application.Services.GetUser;
using Domain;
using Domain.Gateway;
using Infrastructure;
using ReDomainAPI.Middlewares;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Application.Services.Login;
using Application.Services.Spin;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("my-secret-key-is-long-enough-32chars!")),
            ValidateIssuer = false,
            ValidateAudience = false,
        };
    });
builder.Services.AddOpenApi();


builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ILoginApplicationService, LoginApplicationService>();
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
builder.Services.AddScoped<UserRepositoryGateway, SqlUserRepository>();
builder.Services.AddScoped<IGetUserService, GetUserService>();

var secretKey = builder.Configuration["JwtSettings:SecretKey"]!;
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