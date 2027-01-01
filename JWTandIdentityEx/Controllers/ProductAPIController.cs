using JWTandIdentityEx.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JWTandIdentityEx.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductAPIController : ControllerBase
    {
        CompanyContext cc;
        public ProductAPIController(CompanyContext cc)
        {
            this.cc = cc;
        }

        [HttpGet]
        public IActionResult GetPrdoucts()
        {
            var res = this.cc.Products.ToList();
            return Ok(res);
        }
    }
}
