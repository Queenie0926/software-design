using System.Collections.Generic;

namespace TaskManagementSystem
{
    public abstract class AbstractTask
    {
        public int TaskID { get; set; }

        public string Title { get; set; } = "";

        public int PriorityLevel { get; set; }

        public List<AbstractTask> SubTasks { get; set; } = new();

       
        public abstract int CalculateWorkload();
    }
}