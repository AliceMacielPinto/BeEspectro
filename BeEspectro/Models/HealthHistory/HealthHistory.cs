namespace BeEspectro.Models.HealthHistory
{
    public class HealthTreatment
    {
        public int HealthTreatmentId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
       // public string Doctor { get; set; } = string.Empty;
        public string? File { get; set; }

        public string PatientEmail { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
     //   public string ResponsibleDoctorEmail { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Location { get; set; }
        public string? Observations { get; set; }

        public string Status { get; set; } = "Ativo";

        public DateTime DateCreated { get; set; } = DateTime.Now;
        public DateTime? LastUpdated { get; set; }

      //  public string? ApprovedBy { get; set; }
     //   public DateTime? ApprovedAt { get; set; }

      //  public string? CreatedBy { get; set; }
     //   public string? CreatedIp { get; set; }
      //  public DateTime? CreatedAt { get; set; }
    //    public string? RejectionReason { get; set; }

    }
}