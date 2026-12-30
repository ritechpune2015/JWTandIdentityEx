using JWTandIdentityEx.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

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

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();


app.Run();
