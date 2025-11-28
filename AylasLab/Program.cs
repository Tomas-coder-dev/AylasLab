using AylasLab.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Leer configuración JWT
var configuration = builder.Configuration;
var jwtKey = configuration["Jwt:Key"] ?? throw new Exception("Jwt:Key missing");
var jwtIssuer = configuration["Jwt:Issuer"];
var jwtAudience = configuration["Jwt:Audience"];

// Servicios
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "AylasLab API", Version = "v1" });

    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingrese 'Bearer' seguido de un espacio y su token JWT."
    };
    c.AddSecurityDefinition("Bearer", securityScheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { securityScheme, new string[] { } }
    });
});

// Autenticación JWT (el paquete que pidió el profe)
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ClockSkew = TimeSpan.FromSeconds(30)
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

// === USUARIOS PROPIOS EN MEMORIA (sin BD) ===
var users = new List<ApplicationUser>
{
    new ApplicationUser
    {
        Id = 1,
        UserName = "htorrico",
        Email = "htorrico@example.com",
        Password = "123456",
        Role = "Administrador"
    },
    new ApplicationUser
    {
        Id = 2,
        UserName = "vendedor1",
        Email = "vendedor1@example.com",
        Password = "vendedorpass",
        Role = "Vendedor"
    }
};

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// 7. Minimal API /security/createtoken usando usuarios en memoria
app.MapPost("/security/createtoken", (UserRequest request) =>
{
    if (request?.UserName == null || request?.Password == null)
        return Results.BadRequest(new { message = "UserName y Password requeridos" });

    var user = users.FirstOrDefault(u =>
        u.UserName.Equals(request.UserName, StringComparison.OrdinalIgnoreCase) &&
        u.Password == request.Password);

    if (user == null)
        return Results.Unauthorized();

    var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

    var claims = new[]
    {
        new Claim(ClaimTypes.Role, user.Role),
        new Claim("Id", user.Id.ToString()),
        new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
        new Claim(JwtRegisteredClaimNames.Email, user.Email),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

    var tokenDescriptor = new SecurityTokenDescriptor
    {
        Subject = new ClaimsIdentity(claims),
        Expires = DateTime.UtcNow.AddMinutes(5), // como en la guía
        Issuer = jwtIssuer,
        Audience = jwtAudience,
        SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256Signature)
    };

    var tokenHandler = new JwtSecurityTokenHandler();
    var token = tokenHandler.CreateToken(tokenDescriptor);
    var jwtToken = tokenHandler.WriteToken(token);

    return Results.Ok(new { token = jwtToken });
}).AllowAnonymous();

app.Run();