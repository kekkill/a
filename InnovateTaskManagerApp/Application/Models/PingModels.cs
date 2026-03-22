namespace InnovateTaskManagerApp.Application.Models
{
    public class PingResponse
    {
        public string Message { get; set; }
        public DateTime ServerTimeUtc { get; set; }

        public PingResponse()
        {
            Message = string.Empty;
        }
    }
}