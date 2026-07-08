using ASPKnjizara.API;
using ASPKnjizara.API.Middlewares;
using ASPKnjizara.DataAccess;
using Domain;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var settings = builder.Configuration.Get<AppSettings>();
builder.Services.AddHttpContextAccessor();
builder.Services.SetupApplication(settings);

builder.Services.AddAuthentication(options =>
{
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultSignInScheme = JwtBearerDefaults.AuthenticationScheme;

}).AddJwtBearer(cfg =>
{
    cfg.RequireHttpsMetadata = false;
    cfg.SaveToken = true;
    cfg.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = settings.JwtSettings.Issuer,
        ValidateIssuer = true,
        ValidAudience = "Any",
        ValidateAudience = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.JwtSettings.SecretKey)),
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,    
        ClockSkew = TimeSpan.Zero
    };
    cfg.Events.OnTokenValidated = context =>
    {
        var dbContext = context.HttpContext.RequestServices.GetRequiredService<ASPContext>();
        var token = context.HttpContext.Request.Headers["Authorization"].ToString().Split(" ")[1];
        var tokenObj = new JwtSecurityTokenHandler().ReadJwtToken(token);

        var tokenId = tokenObj.Claims.FirstOrDefault(x => x.Type == "TokenId")?.Value;
        AuthToken authToken = dbContext.AuthTokens.FirstOrDefault(x => x.TokenId == tokenId);

        if(authToken == null || authToken.Invalidated_at.HasValue)
        {
            context.Fail("Unauthorized");
        }

        return Task.CompletedTask;

    };

});

var app = builder.Build();

//var config = app.Services.GetService<AppSettings>();

app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

app.UseAuthorization();

app.UseStaticFiles();

app.MapControllers();

app.Run();
