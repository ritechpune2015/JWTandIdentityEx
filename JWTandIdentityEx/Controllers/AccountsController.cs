using JWTandIdentityEx.Dtos;
using JWTandIdentityEx.Models;
using JWTandIdentityEx.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JWTandIdentityEx.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        UserManager<AppUser> _usermanager;
        SignInManager<AppUser> _signInManager;
        IToken tokensvr;
        public AccountsController(UserManager<AppUser> usermanager,SignInManager<AppUser> signInManager,IToken tokensvr)
        { 
         this._usermanager =usermanager;
         this._signInManager =signInManager;
         this.tokensvr = tokensvr;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto rec)
        {
            // create new user 
            var appuser = new AppUser() { 
             FirstName=rec.FirstName,
             LastName=rec.LastName,
             Email =rec.EmailID,
             Address=rec.Address,
             MobileNo=rec.MobileNo,
             UserName=rec.EmailID    // loggin
            };
            var res= await this._usermanager.CreateAsync(appuser,rec.Password);
            if (res.Succeeded)
            {
                return Ok(appuser);
            }
            else
            {
                List<string> errors = new List<string>();
                foreach (var temp in res.Errors)
                {
                    errors.Add(temp.Description);
                }

                return BadRequest(errors);
            }
        }

        [HttpPost("login")]
        public async  Task<IActionResult> Login(LoginDto rec)
        {
            var user = await this._usermanager.Users.FirstOrDefaultAsync(p => p.UserName == rec.EmailID);
            if (user == null)
            {
                return BadRequest(new LoginResultDto()
                {
                     IsSuccess=false,
                     Message="Invalid User",
                     Name="",
                     Token=""
                });
            }

            var res=await this._signInManager.CheckPasswordSignInAsync(user, rec.Password,false);
            if (res.Succeeded)
            {
                var token = this.tokensvr.GenerateToken(user);
                return Ok(new LoginResultDto()
                {
                    IsSuccess = true,
                    Message = "Logged In Successfully!",
                    Name = user.FirstName,
                    Token = token
                });
            }
            else
            {
                return BadRequest("Invalid User Name and Password!");
            }
        }
    }
}
