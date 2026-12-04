namespace WebApp.DatabaseLibrary.DTOs
{
    public class UpdateArtistDTO
    {
        public string Name { get; set; } = "";
        public string? Bio { get; set; }
        public string? AvatarUrl { get; set; }
    }
}
