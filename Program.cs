using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var chaveJwt = "AulaJwt_Chave_Secreta_Com_32_Caracteres_Minimo_2026";
builder.Services
 .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
 .AddJwtBearer(opcoes =>
 {
     opcoes.TokenValidationParameters = new TokenValidationParameters
     {
    ValidateIssuer = false,
 ValidateAudience = false,
 ValidateLifetime = true,
 ValidateIssuerSigningKey = true,
 IssuerSigningKey = new SymmetricSecurityKey(
 Encoding.UTF8.GetBytes(chaveJwt)),
 ClockSkew = TimeSpan.Zero
 }
;
 });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthentication(); // identifica o usuário pelo token
app.UseAuthorization(); // verifica se pode acessar a rota

app.MapControllers();

app.Run();