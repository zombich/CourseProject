using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp.DatabaseLibrary.DTOs;
using WebApp.Helpers;

namespace WebApp.Pages
{
    public class ArtistModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IWebHostEnvironment _enviroment;

        public ArtistDetailsDTO? Artist { get; set; }
        public string? StatusMessage { get; set; }
        public string? ErrorMessage { get; set; }

        [BindProperty] public string Name { get; set; } = "";
        [BindProperty] public string? Bio { get; set; }
        [BindProperty] public IFormFile? AvatarFile { get; set; }

        public ArtistModel(IHttpClientFactory httpClientFactory, IWebHostEnvironment enviroment)
        {
            _httpClientFactory = httpClientFactory;
            _enviroment = enviroment;
        }

        public async Task<IActionResult> OnGetAsync(int id = 1, string? status = null, string? error = null)
        {
            StatusMessage = status;
            ErrorMessage = error;

            var client = SiteHelper.GetApiClient(_httpClientFactory, User);
            var response = await client.GetAsync($"api/tracks/artist/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return RedirectToPage("/Index");
            }

            Artist = await response.Content.ReadFromJsonAsync<ArtistDetailsDTO>();
            if (Artist is null)
            {
                return RedirectToPage("/Index");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostUpdateAvatarAsync(int id)
        {
            if (User.Identity?.IsAuthenticated != true)
                return RedirectToPage("/Login");

            if (AvatarFile is not null && AvatarFile.Length > 0)
            {
                var extension = Path.GetExtension(AvatarFile.FileName).ToLowerInvariant();
                if (extension is ".png" or ".jpg" or ".jpeg" or ".webp")
                {
                    var folder = Path.Combine(_enviroment.WebRootPath, "images", "artists");
                    Directory.CreateDirectory(folder);
                    var fileName = $"{Guid.NewGuid():N}{extension}";
                    var fullPath = Path.Combine(folder, fileName);
                    await using var stream = new FileStream(fullPath, FileMode.Create);
                    await AvatarFile.CopyToAsync(stream);

                    var client = SiteHelper.GetApiClient(_httpClientFactory, User);
                    var response = await client.PostAsJsonAsync($"api/manage/artists/{id}/update", new UpdateArtistDTO
                    {
                        Name = string.Empty,
                        Bio = null,
                        AvatarUrl = $"/images/artists/{fileName}"
                    });

                    if (response.IsSuccessStatusCode)
                        return RedirectToPage("/Artist", new { id, status = "Картинка обновлена." });

                    return RedirectToPage("/Artist", new { id, error = await SiteHelper.GetErrorAsync(response, "Не удалось обновить картинку.") });
                }
            }

            return RedirectToPage("/Artist", new { id });
        }

        public async Task<IActionResult> OnPostUpdateBioAsync(int id)
        {
            if (User.Identity?.IsAuthenticated != true)
                return RedirectToPage("/Login");

            var client = SiteHelper.GetApiClient(_httpClientFactory, User);
            var response = await client.PostAsJsonAsync($"api/manage/artists/{id}/update", new UpdateArtistDTO
            {
                Name = Name,
                Bio = Bio ?? string.Empty,
                AvatarUrl = null
            });

            if (response.IsSuccessStatusCode)
                return RedirectToPage("/Artist", new
                {
                    id,
                    status = "Карточка артиста обновлена."
                });

            return RedirectToPage("/Artist", new
            {
                id,
                error = await SiteHelper.GetErrorAsync(response, "Не удалось обновить карточку.")
            });
        }
    }
}
