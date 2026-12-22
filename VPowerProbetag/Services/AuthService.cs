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
        private readonly PasswortService _passwordService;

        public AuthService(IUnitOfWorkFactory uowFactory, PasswortService passwordService) : base(uowFactory)
        {
            _passwordService = passwordService;
        }

        public async Task<bool> LoginAsync(HttpContext httpContext, string login, string password)
        {
            await using var uow = await _uowFactory.CreateAsync();
            var userRepository = uow.GetRepository<UserRepository>();

            var user = await userRepository.GetByLoginAsync(login);
            if (user is null || !_passwordService.Check(user, password))
                return false;

            var rights = await userRepository.GetRightTypesAsync(user.Id);

            await httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                CreatePrincipal(user, rights));

            return true;
        }

        /// <returns>Dieselbe Instanz ohne Änderung, eine neue bei Änderungen, null wenn es den Benutzer nicht mehr gibt.</returns>
        public async Task<ClaimsPrincipal?> RefreshPrincipalAsync(ClaimsPrincipal principal)
        {
            if (!int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
                return null;

            await using var uow = await _uowFactory.CreateAsync();
            var userRepository = uow.GetRepository<UserRepository>();

            var user = await userRepository.GetByIdAsync(userId);
            if (user is null)
                return null;

            var rights = await userRepository.GetRightTypesAsync(userId);
            var currentRights = principal.FindAll(AppClaimTypes.Right).Select(c => c.Value).ToHashSet();

            return principal.Identity?.Name == user.Login && currentRights.SetEquals(rights.Select(r => r.ToString()))
                ? principal
                : CreatePrincipal(user, rights);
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

        public Task LogoutAsync(HttpContext httpContext)
        {
            return httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        public static string GetSafeReturnUrl(string? returnUrl)
        {
            return returnUrl is { } url && url.StartsWith('/') && !url.StartsWith("//") ? url : "/";
        }
    }
}
