using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Domain.Enums;


namespace TaskFlow.Domain.Entities
{

    public class TaskItem
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public Priority Priority { get; set; }

        public Enums.TaskStatus Status { get; set; } = Enums.TaskStatus.Pending;

        public int StoryPoints { get; set; }

        public DateTime DueDate { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;

        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public int ProjectId { get; set; }

        public Project Project { get; set; } = null!;

        public ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();

        public ICollection<TaskLabel> TaskLabels { get; set; } = new List<TaskLabel>();
    }
}
