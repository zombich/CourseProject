namespace WebApp.DatabaseLibrary.DTOs
{
    public class ArtistDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? Bio { get; set; }
        public string? AvatarUrl { get; set; }
    }
}
