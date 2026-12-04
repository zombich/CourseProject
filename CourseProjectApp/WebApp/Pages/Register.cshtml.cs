using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
using WebApp.DatabaseLibrary.DTOs;
using WebApp.Helpers;

namespace WebApp.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public RegisterModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty]
        public string Username { get; set; } = "";

        [BindProperty]
        public string Email { get; set; } = "";

        [BindProperty]
        public string Password { get; set; } = "";

        public string? ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToPage("/Index");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Username) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Заполните все обязательные поля.";
                return Page();
            }

            var client = _httpClientFactory.CreateClient("TracksApi");
            var response = await client.PostAsJsonAsync("api/users/register", new RegisterRequestDTO
            {
                Username = Username,
                Email = Email,
                Password = Password
            });

            if (!response.IsSuccessStatusCode)
            {
                ErrorMessage = await SiteHelper.GetErrorAsync(response, "Произошла ошибка при регистрации. Проверьте свои данные.");
                return Page();
            }

            string token = (await response.Content.ReadAsStringAsync()).Trim('"');
            await SignInAsync(token);

            return RedirectToPage("/Index");
        }

        private async Task SignInAsync(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            var claims = new List<Claim> { new Claim("AccessToken", token) };
            foreach (var claim in jwt.Claims)
            {
                if (claim.Type == "unique_name" || claim.Type == ClaimTypes.Name)
                    claims.Add(new Claim(ClaimTypes.Name, claim.Value));
                else if (claim.Type == "role" || claim.Type == ClaimTypes.Role)
                    claims.Add(new Claim(ClaimTypes.Role, claim.Value));
                else if (claim.Type == "nameid" || claim.Type == ClaimTypes.NameIdentifier)
                    claims.Add(new Claim(ClaimTypes.NameIdentifier, claim.Value));
                else
                    claims.Add(claim);
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(60)
                });
        }
    }
}
