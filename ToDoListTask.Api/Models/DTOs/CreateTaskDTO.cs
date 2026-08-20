using System.ComponentModel.DataAnnotations;

namespace ToDoListTask.Api.Models.DTOs
{
    public class CreateTaskDTO
    {
        [Required]
        [MaxLength(50)]
        public string Title { get; set; }
        [MaxLength(200)]
        public string? Description { get; set; }
        [Required]
        public DateTime? DueDate { get; set; }

    }
}
