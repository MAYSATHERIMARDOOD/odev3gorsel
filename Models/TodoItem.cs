namespace odev3gorsel.Models
{
    public class TodoItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string TaskName { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } = false;
    }
}