using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace Persentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class APIBaseController : ControllerBase
    {
        protected string GetEmailFromToken() => User.FindFirstValue(ClaimTypes.Email);

    }
}
