namespace VPowerProbetag.Config
{
    using Microsoft.AspNetCore.Authorization;
    using VPowerProbetag.Enums;

    public class AuthorizeRightAttribute : AuthorizeAttribute
    {
        public AuthorizeRightAttribute(RightTypes right)
        {
            Policy = right.ToString();
        }
    }
}
