namespace SecurityBot.Model
{
    public class SecurityIncident
    {
        public int Id { get; set; }

        public long UserId { get; set; }

        public string Username { get; set; } = "";

        public string Message { get; set; } = "";

        public int RiskScore { get; set; }

        public string ActionTaken { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
