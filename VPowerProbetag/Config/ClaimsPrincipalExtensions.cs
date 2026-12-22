using System.Security.Claims;
using VPowerProbetag.EntityFramework;
using VPowerProbetag.Enums;

namespace VPowerProbetag.Config
{
    public static class ClaimsPrincipalExtensions
    {
        public static bool HasRight(this ClaimsPrincipal user, RightTypes right)
        {
            return user.HasClaim(AppClaimTypes.Right, right.ToString());
        }
    }
}
