namespace TaskFLow.Models.DTOs.Project
{
    public class GetProjectDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Version { get; set; }
        public int AdminId { get; set; }

        public int TasksCount {  get; set; }
    }
}
