namespace WebApp.DatabaseLibrary.DTOs
{
    public class AnnotationCommentDTO
    {
        public int Id { get; set; }
        public int AuthorId { get; set; }
        public string AuthorUsername { get; set; } = "";
        public string AuthorRole { get; set; } = "";
        public string Content { get; set; } = "";
        public DateTime? CreatedAt { get; set; }
        public int LikesCount { get; set; }
    }
}
