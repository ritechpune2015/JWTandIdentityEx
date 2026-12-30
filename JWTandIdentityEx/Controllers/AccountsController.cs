using JWTandIdentityEx.Dtos;
using JWTandIdentityEx.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JWTandIdentityEx.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        UserManager<AppUser> _usermanager;
        public AccountsController(UserManager<AppUser> usermanager)
        { 
         this._usermanager =usermanager;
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
    }
}
