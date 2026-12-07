namespace WebApp.DatabaseLibrary.DTOs
{
    public class CreateAlbumDTO
    {
        public string Title { get; set; } = "";
        public DateOnly ReleaseDate { get; set; }
        public string CoverImageUrl { get; set; } = "";
        public List<int> ArtistIds { get; set; } = new();
    }
}
