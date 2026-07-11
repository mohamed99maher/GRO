namespace SmartAdaptiveLearningPlatform.BLL
{
    public class RoadmapCertificateResponseDto
    {
        public int CertificateId { get; set; }
        public string CertificateCode { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string DownloadUrl { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string RoadmapTitle { get; set; } = string.Empty;
    }
}
