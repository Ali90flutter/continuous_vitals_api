namespace PatientMonitorApi.Models
{
    public class PatientVitalDto
    {
        public string MrNo { get; set; } = "";
        public string MrName { get; set; } = "";
        public int VisitNo { get; set; }
        public int? HRate { get; set; }
        public decimal? Saturation { get; set; }
        public string BloodPressure { get; set; } = "";
        public string Priority { get; set; } = "";
        public int Status { get; set; }
    }
}
