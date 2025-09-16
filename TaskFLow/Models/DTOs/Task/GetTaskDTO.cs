namespace TaskFLow.Models.DTOs.Task
{
    public class GetTaskDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
       
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; } 
        public int ProjectId { get; set; }

        public int UserId { get; set; }

        public int CommentsCount;
    }
}
