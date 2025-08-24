namespace BLL.DTO
{
    public class UpdateTaskDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; }
        public DateOnly? DueDate { get; set; }
        public int? AssignedToUserId { get; set; }
    }
}
