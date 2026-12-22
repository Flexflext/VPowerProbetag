using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Radzen;
using VPowerProbetag.AppSettingsOptions;
using VPowerProbetag.Components;
using VPowerProbetag.Config;
using VPowerProbetag.EntityFramework;
using VPowerProbetag.EntityFramework.UnitOfWorks;
using VPowerProbetag.Enums;
using VPowerProbetag.Infrastructure;
using VPowerProbetag.Services;

namespace VPowerProbetag
{
    public class Program
    {
        public async static Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' wurde nicht gefunden.");

            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddRadzenComponents();

            var seedingEnabled = builder.Configuration.GetValue<bool>("Seeding:Enabled");
            var recreateOnStartup = builder.Configuration.GetValue<bool>("Seeding:RecreateOnStartup");

            builder.Services.AddDbContextFactory<AppDbContext>(options =>
            {
                options.UseSqlServer(connectionString);

                if (seedingEnabled)
                {
                    options.UseSeeding((context, _) => DbSeeder.Seed(context))
                           .UseAsyncSeeding((context, _, ct) => DbSeeder.SeedAsync(context, ct));
                }
            });

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/login";
                options.LogoutPath = "/logout";
                options.AccessDeniedPath = "/access-denied";
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
                options.SlidingExpiration = true;
                options.Events.OnValidatePrincipal = RefreshRightsAsync;
            }
            );


            builder.Services.AddAuthorization(options =>
            {
                foreach (var right in Enum.GetValues<RightTypes>())
                {
                    options.AddPolicy(right.ToString(), policy =>
                        policy.RequireClaim(AppClaimTypes.Right, right.ToString()));
                }
            });



            builder.Services.AddAuthorization();
            builder.Services.AddCascadingAuthenticationState();
            builder.Services.AddSingleton<PasswortService>();
            builder.Services.AddSingleton<IUnitOfWorkFactory, UnitOfWorkFactory>();
            builder.Services.AddAppServices();
            builder.Services.AddSingleton<RightsChangedNotifier>();
            builder.Services.AddSingleton(TimeProvider.System);
            builder.Services.AddSingleton<PhoneUploadLinks>();
            builder.Services.AddScoped<AuthenticationStateProvider, LiveAuthenticationStateProvider>();

            builder.Services.Configure<VehicleScanOptions>(builder.Configuration.GetSection(VehicleScanOptions.SectionName));
            builder.Services.AddHttpClient<IVehicleDocumentScanner, Fahrzeugschein24Scanner>((sp, client) =>
            {
                client.BaseAddress = new Uri(sp.GetRequiredService<IOptions<VehicleScanOptions>>().Value.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(60);
            });

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
                await using var db = await factory.CreateDbContextAsync();

                if (recreateOnStartup && app.Environment.IsDevelopment())
                    await db.Database.EnsureDeletedAsync();


                await db.Database.EnsureCreatedAsync();
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.MapPost("/logout", async (HttpContext ctx, AuthService auth) =>
            {
                await auth.LogoutAsync(ctx);
                return Results.Redirect("/login");
            });

            app.Run();
        }

        private static async Task RefreshRightsAsync(CookieValidatePrincipalContext context)
        {
            // Für Dateien wie CSS und Skripte ist keine Datenbankabfrage nötig.
            if (context.Principal is null || Path.HasExtension(context.Request.Path))
                return;

            var authService = context.HttpContext.RequestServices.GetRequiredService<AuthService>();
            var principal = await authService.RefreshPrincipalAsync(context.Principal);

            if (principal is null)
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
            else if (!ReferenceEquals(principal, context.Principal))
            {
                context.ReplacePrincipal(principal);
                context.ShouldRenew = true;
            }
        }
    }
}
