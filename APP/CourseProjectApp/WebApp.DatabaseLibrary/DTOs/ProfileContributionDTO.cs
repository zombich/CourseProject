namespace WebApp.DatabaseLibrary.DTOs
{
    public class ProfileContributionDTO
    {
        public int AnnotationId { get; set; }
        public int TrackId { get; set; }
        public string TrackTitle { get; set; } = "";
        public int AlbumId { get; set; }
        public string AlbumTitle { get; set; } = "";
        public string AlbumImage { get; set; } = "";
        public int PublicationYear { get; set; }
        public string Content { get; set; } = "";
        public DateTime? CreatedAt { get; set; }
        public int LikesCount { get; set; }
        public bool IsLikedByCurrentUser { get; set; }
        public int CommentsCount { get; set; }
        public List<AnnotationCommentDTO> Comments { get; set; } = new();
    }
}
