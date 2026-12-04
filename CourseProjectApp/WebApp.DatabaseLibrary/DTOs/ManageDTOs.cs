namespace WebApp.DatabaseLibrary.DTOs
{
    public class CreateArtistDTO
    {
        public string Name { get; set; } = "";
        public string? Bio { get; set; }
        public string? AvatarUrl { get; set; }
    }
}
