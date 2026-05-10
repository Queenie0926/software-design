namespace TaskManagementSystem
{
    public class ProjectTask : AbstractTask
    {
        public int EstimatedHours { get; set; }

        public override int CalculateWorkload()
        {
           
            return EstimatedHours + SubTasks.Count;
        }
    }
}