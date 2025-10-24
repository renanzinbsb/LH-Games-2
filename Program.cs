 using Microsoft.IdentityModel.Tokens;


  // Forma de autenticacão.
 builder.Services.AddAuthentication(options =>
 {
 options.DefaultAuthenticateScheme = "JwtBearer";
 options.DefaultChallengeScheme = "JwtBearer";
 })
 // Parâmetros de validacão do token.
 .AddJwtBearer("JwtBearer", options =>
 {
 options.TokenValidationParameters = newTokenValidationParameters
 {
 // Valida quem está solicitando.
 ValidateIssuer = true,
 // Valida quem está recebendo.
 ValidateAudience = true,
 // Define se o tempo de expiração será validado.
 ValidateLifetime = true,
 // Criptografia e validação da chave de autenticacão.
 IssuerSigningKey = new
 SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes("exoapi-chave
autenticacao")),
 // Valida o tempo de expiração do token.
 ClockSkew = TimeSpan.FromMinutes(30),
 // Nome do issuer, da origem.
 ValidIssuer = "exoapi.webapi",
 // Nome do audience, para o destino.
 ValidAudience = "exoapi.webapi"
 };
 });


