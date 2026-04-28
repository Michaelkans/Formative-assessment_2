public class ServiceRequest
{
    public Resident Resident { get; set; }
    public string RequestType { get; set; }
    public int PriorityLevel { get; set; }   // 1–5
    public int SeverityLevel { get; set; }   // 1–10
    public int ResolutionHours { get; set; }

    public ServiceRequest(Resident resident, string requestType, int priority, int severity, int resolutionHours)
    {
        Resident = resident;
        RequestType = requestType;
        PriorityLevel = priority;
        SeverityLevel = severity;
        ResolutionHours = resolutionHours;
    }

    public double CalculateUrgencyScore()
    {
        // Simple formula: higher priority + severity, lower resolution time = higher urgency
        return (PriorityLevel * 2 + SeverityLevel) / (ResolutionHours > 0 ? ResolutionHours : 1.0);
    }

    public override string ToString()
    {
        return $"Request: {RequestType}, Priority: {PriorityLevel}, Severity: {SeverityLevel}, Resolution Hours: {ResolutionHours}";
    }
}
