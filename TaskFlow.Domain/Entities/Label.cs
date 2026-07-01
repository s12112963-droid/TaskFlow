using System;
using System.Collections.Generic;
using System.Text;

namespace TaskFlow.Domain.Entities
{

    public class Label
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public ICollection<TaskLabel> TaskLabels { get; set; } = new List<TaskLabel>();
    }
}
