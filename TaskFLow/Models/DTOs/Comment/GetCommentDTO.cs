namespace TaskFLow.Models.DTOs.Comment
{
    public class GetCommentDTO
    {
        public int Id { get; set; }
        public string Content { get; set; }

        public DateTime CreatedAt { get; set; } 
        public DateTime UpdatedAt { get; set; }

        public int UserId { get; set; }
        public int TaskId { get; set; }
    }
}
