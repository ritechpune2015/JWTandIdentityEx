using JWTandIdentityEx.Models;
using JWTandIdentityEx.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opt =>
{

    opt.AddSecurityDefinition("Bearer", new
    OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your valid JWT token.\n\nExample:`Bearer abc123def456`"
    } );

    opt.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                   Reference = new OpenApiReference
       {
         Type = ReferenceType.SecurityScheme,
         Id = "Bearer"
       }
            },
        Array.Empty<string>()
     }
   });

});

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

builder.Services.AddCors(opt =>
{
    opt.AddDefaultPolicy(builder =>
    {
        builder.AllowAnyHeader();
        builder.AllowAnyMethod();
        builder.AllowAnyOrigin();
    });
});
var app = builder.Build();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();


app.Run();
