namespace InnovateTaskManagerApp.Application.Models
{
    public class CreatePriorityRequest
    {
        public string Name { get; set; } = string.Empty;

        public int Level { get; set; }
    }
}