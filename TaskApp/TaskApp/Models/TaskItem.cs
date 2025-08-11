using System;
using System.ComponentModel.DataAnnotations;

namespace TaskApp.Models
{
    public enum PriorityLevel
    {
        Low,
        Medium,
        High
    }

    public class TaskItem
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Name { get; set; }

        [DataType(DataType.MultilineText)]
        public string Description { get; set; }

        public bool IsCompleted { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // New properties
        [Display(Name = "Due Date")]
        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }

        [Display(Name = "Priority Level")]
        public PriorityLevel Priority { get; set; } = PriorityLevel.Medium;

        [StringLength(100)]
        public string Category { get; set; }
    }
}
