namespace BeEspectro.Models.HealthHistory
{
    public class HealthTherapy
    {
        public int HealthTherapyId { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public string? File { get; set; }

        public string PatientEmail { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;

        public DateTime Date { get; set; }
        public string? Location { get; set; }
        public string? Observations { get; set; }

        public string Status { get; set; } = "Ativo";

        public DateTime DateCreated { get; set; } = DateTime.Now;
        public DateTime? LastUpdated { get; set; }
    }
}
