using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Radzen;
using VPowerProbetag.AppSettingsOptions;
using VPowerProbetag.Client.Pages;
using VPowerProbetag.Components;
using VPowerProbetag.Config;
using VPowerProbetag.EntityFramework;
using VPowerProbetag.EntityFramework.UnitOfWorks;
using VPowerProbetag.Enums;
using VPowerProbetag.Services;

namespace VPowerProbetag
{
    public class Program
    {
        public async static Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Connection String aus appsettings.json auslesen
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' wurde nicht gefunden.");

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents()
                .AddInteractiveWebAssemblyComponents();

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

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseWebAssemblyDebugging();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode()
                .AddInteractiveWebAssemblyRenderMode()
                .AddAdditionalAssemblies(typeof(Client._Imports).Assembly);

            app.MapPost("/logout", async (HttpContext ctx, AuthService auth) =>
            {
                await auth.LogoutAsync(ctx);
                return Results.Redirect("/login");
            });

            app.Run();
        }
    }
}
