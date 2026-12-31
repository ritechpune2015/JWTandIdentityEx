using JWTandIdentityEx.Models;
using JWTandIdentityEx.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContextPool<CompanyContext>(
     opt=>opt.UseSqlServer(builder.Configuration.GetConnectionString("scon"))
    );

builder.Services.AddIdentity<AppUser, IdentityRole>(

/*     opt => {
         opt.Password.RequiredLength = 6;
         opt.Password.RequireUppercase = false;
         opt.Password.RequiredUniqueChars = 0;
     } */

    )
    .AddEntityFrameworkStores<CompanyContext>();

//var issuer = builder.Configuration.GetSection("JWT").GetValue<string>("issuer");

var issuer = builder.Configuration["JWT:issuer"];
var auidence = builder.Configuration["JWT:audience"];
var key = builder.Configuration["JWT:key"];
var keybytes = Encoding.UTF8.GetBytes(key);
var issuerkey = new SymmetricSecurityKey(keybytes);

 builder.Services.AddAuthentication(opt => {
     opt.DefaultAuthenticateScheme =
     opt.DefaultChallengeScheme =
     opt.DefaultScheme =
     opt.DefaultForbidScheme =
     opt.DefaultSignInScheme =
     opt.DefaultSignOutScheme = JwtBearerDefaults.AuthenticationScheme;
 }).AddJwtBearer(opt => {
     opt.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
     {
         ValidateIssuer = true,
         ValidateAudience = true,
         ValidateLifetime =true,
         ValidateIssuerSigningKey= true,
         ValidIssuer=issuer,
         ValidAudience=auidence,
         IssuerSigningKey=issuerkey
     };
 });

builder.Services.AddScoped<IToken, TokenService>();


var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();


app.Run();
