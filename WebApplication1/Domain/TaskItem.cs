namespace WebApplication1.Domain
{
    public class TaskItem
    {
        public int id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public bool IsCompleted { get; set; }
    }
}
