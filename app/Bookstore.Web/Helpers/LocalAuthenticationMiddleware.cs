using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Bookstore.Domain.Customers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Owin;

namespace Bookstore.Web.Helpers
{
    public class LocalAuthenticationMiddleware
    {
        private const string UserId = "FB6135C7-1464-4A72-B74E-4B63D343DD09";

        private readonly ICustomerService _customerService;
        private readonly RequestDelegate _next;

        public LocalAuthenticationMiddleware(RequestDelegate next, ICustomerService customerService)
        {
            _customerService = customerService;
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Path.Value.StartsWith("/Authentication/Login"))
            {
                await CreateClaimsPrincipalAsync(context);

                await SaveCustomerDetailsAsync(context);

                var cookieOptions = new Microsoft.AspNetCore.Http.CookieOptions
                {
                    Expires = DateTime.Now.AddDays(1)
                };
                context.Response.Cookies.Append("LocalAuthentication", "true", cookieOptions);

                context.Response.Redirect("/");
                return;
            }
            else if (context.Request.Cookies.ContainsKey("LocalAuthentication"))
            {
                await CreateClaimsPrincipalAsync(context);

                await SaveCustomerDetailsAsync(context);

                await _next(context);
            }
            else
            {
                await _next(context);
            }
        }

        private async Task CreateClaimsPrincipalAsync(HttpContext context)
        {
            var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);

            identity.AddClaim(new Claim(ClaimTypes.Name, "bookstoreuser"));
            identity.AddClaim(new Claim("nameidentifier", UserId));
            identity.AddClaim(new Claim("given_name", "Bookstore"));
            identity.AddClaim(new Claim("family_name", "User"));
            identity.AddClaim(new Claim(ClaimTypes.Role, "Administrators"));

            var principal = new ClaimsPrincipal(identity);
            context.User = principal;

            await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        }

        private async Task SaveCustomerDetailsAsync(HttpContext context)
        {
            var identity = context.User.Identity as ClaimsIdentity;

            if (identity != null)
            {
                var dto = new CreateOrUpdateCustomerDto(
                    identity.FindFirst("nameidentifier")?.Value,
                    identity.Name,
                    identity.FindFirst("given_name")?.Value,
                    identity.FindFirst("family_name")?.Value);

                await _customerService.CreateOrUpdateCustomerAsync(dto);
            }
        }
    }
}