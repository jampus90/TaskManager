using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Communication.Enums;

namespace TaskManager.Communication.Responses;
public class TaskResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public PriorityType Priority { get; set; }
    public TaskStatuses Status { get; set; }
}
