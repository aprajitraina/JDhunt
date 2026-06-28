namespace JDhunt.Application.DTOs;

public class DashboardStatsDto
{
    public int TotalApplications { get; set; }
    public int Draft { get; set; }
    public int Applied { get; set; }
    public int Interview { get; set; }
    public int Rejected { get; set; }
    public int Offer { get; set; }
}
