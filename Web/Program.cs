using FluentValidation;
using Microsoft.AspNetCore.Authentication.Cookies;
using Web.ApiClients;
using Web.Filters;
using Web.Handlers;
using Web.Mappings;

namespace Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews(options =>
            {
                options.Filters.Add<ValidationFilter>();
            });

            // Configure standard Cookie Authentication for the browser session
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Login";
                    options.AccessDeniedPath = "/Account/AccessDenied";
                    options.Cookie.Name = "BlogPlatform.Session";
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                    options.ExpireTimeSpan = TimeSpan.FromHours(8);
                    options.SlidingExpiration = true;
                });

            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile<MappingProfile>();
            });

            builder.Services.AddValidatorsFromAssemblyContaining<Program>();


            var apiBaseUrl = builder.Configuration.GetValue<string>("ApiSettings:BaseUrl");

            builder.Services.AddHttpClient<IAuthApiClient, AuthApiClient>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl!);
            });

            builder.Services.AddHttpClient<IUserProfileApiClient, UserProfileApiClient>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl!);
            })
            .AddHttpMessageHandler<ApiAuthHandler>();

            builder.Services.AddHttpClient<IPostsApiClient, PostsApiClient>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl!);
            })
            .AddHttpMessageHandler<ApiAuthHandler>();

            builder.Services.AddHttpClient<IAdminApiClient, AdminApiClient>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl!);
            })
            .AddHttpMessageHandler<ApiAuthHandler>();
            builder.Services.AddHttpClient<ILikeApiClient, LikeApiClient>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl!);
            }).AddHttpMessageHandler<ApiAuthHandler>();
            builder.Services.AddHttpClient<IRateApiClient, RateApiClient>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl!);
            }).AddHttpMessageHandler<ApiAuthHandler>();

            builder.Services.AddHttpClient<ICategoryApiClient, CategoryApiClient>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl!);
            })
            .AddHttpMessageHandler<ApiAuthHandler>();

            builder.Services.AddHttpClient<ICommentApiClient, CommentApiClient>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl!);
            })
           .AddHttpMessageHandler<ApiAuthHandler>();

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddTransient<ApiAuthHandler>();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error/500");
                app.UseHsts();
            }
            else
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseStatusCodePagesWithReExecute("/Error/{0}");

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
