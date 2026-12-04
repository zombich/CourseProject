namespace WebApp.DatabaseLibrary.DTOs
{
    public class TrackStatsCsvRowDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string AlbumTitle { get; set; } = "";
        public string Artists { get; set; } = "";
        public long ViewsCount { get; set; }
        public int AnnotationsCount { get; set; }
        public DateOnly ReleaseDate { get; set; }
    }
}
