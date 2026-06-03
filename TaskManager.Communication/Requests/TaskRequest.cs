using System.ComponentModel.DataAnnotations;
using TaskManager.Communication.Enums;
using TaskManager.Communication.Validators;

namespace TaskManager.Communication.Requests;

public class TaskRequest
{
    [Required(ErrorMessage = "Name is required.")]
    [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
    public string Name { get; set; }
    public string Description { get; set; }
    [ValidEnum(typeof(PriorityType))]
    public PriorityType Priority { get; set; }
    [FutureDate]
    public DateTime DueDate { get; set; }
    [ValidEnum(typeof(TaskStatuses))]
    public TaskStatuses Status { get; set; }
}
