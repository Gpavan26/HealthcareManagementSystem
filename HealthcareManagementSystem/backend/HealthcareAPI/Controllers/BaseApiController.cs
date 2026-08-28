using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace HealthcareAPI.Controllers
{
    public abstract class BaseApiController : ControllerBase
    {
        protected int CurrentUserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    }
}
