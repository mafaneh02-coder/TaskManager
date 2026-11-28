using System.ComponentModel.DataAnnotations;

namespace firstProj.Models
{
    public class TaskItem
    {
        [Required]
        public string Title{get; set;}=string.Empty;
        public int Id { get; set; }
        public DateTime? DueDate { get; set; }
        public bool IsCompleted { get; set; }
        public String? Description { get; set; }
    }
}
