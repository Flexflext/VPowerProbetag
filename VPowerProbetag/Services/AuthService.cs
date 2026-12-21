using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using VPowerProbetag.EntityFramework;
using VPowerProbetag.EntityFramework.Entities;
using VPowerProbetag.EntityFramework.Repositories;
using VPowerProbetag.EntityFramework.UnitOfWorks;
using VPowerProbetag.Enums;

namespace VPowerProbetag.Services
{
    public class AuthService : BaseService
    {
        public AuthService(IUnitOfWorkFactory uowFactory) : base(uowFactory)
        {

        }

        public async Task<bool> LoginAsync(HttpContext httpContext, string login, string password)
        {
            await using var uow = await _uowFactory.CreateAsync();
            var userRepository = uow.GetRepository<UserRepo>();

            var user = await userRepository.ValidateCredentialsAsync(login, password);
            if (user is null)
                return false;

            var rights = await userRepository.GetRightTypesAsync(user.Id);

            await httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                CreatePrincipal(user, rights));

            return true;
        }

        private static ClaimsPrincipal CreatePrincipal(User user, IEnumerable<RightTypes> rights)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.Login)
            };

            claims.AddRange(rights.Select(r => new Claim(AppClaimTypes.Right, r.ToString())));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            return new ClaimsPrincipal(identity);
        }

        public Task LogoutAsync(HttpContext httpContext) =>
            httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        public static string GetSafeReturnUrl(string? returnUrl) =>
            returnUrl is { } url && url.StartsWith('/') && !url.StartsWith("//") ? url : "/";

        private static ClaimsPrincipal CreatePrincipal(User user)
        {
            var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Login)
        };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            return new ClaimsPrincipal(identity);
        }
    }
}
