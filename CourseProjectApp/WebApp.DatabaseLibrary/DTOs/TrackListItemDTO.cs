namespace WebApp.DatabaseLibrary.DTOs
{
    public class TrackListItemDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public int AlbumId { get; set; }
        public string AlbumTitle { get; set; } = "";
        public string AlbumImage { get; set; } = "";
        public long ViewsCount { get; set; }
        public int PublicationYear { get; set; }
        public List<ArtistDTO> Artists { get; set; } = new();
    }
}
