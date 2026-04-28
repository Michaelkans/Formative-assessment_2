using System;
using System.Collections.Generic;
using System.Linq;   // ✅ all using directives go right at the top

public class UtilitiesManager
{
    private List<ServiceRequest> requests = new List<ServiceRequest>();
    private List<ServiceRequest> resolved = new List<ServiceRequest>();

    public void AddRequest(ServiceRequest request)
    {
        requests.Add(request);
    }

    public void ShowQueue()
    {
        Console.WriteLine("\n===== Pending Service Requests =====");
        foreach (var req in requests)
        {
            Console.WriteLine($"{req.Resident.Name} - {req.RequestType} | Urgency Score: {req.CalculateUrgencyScore():F2}");
        }
    }

    public void ProcessRequest(int index)
    {
        if (index < 0 || index >= requests.Count)
        {
            Console.WriteLine("Invalid request index.");
            return;
        }

        var req = requests[index];
        requests.RemoveAt(index);
        resolved.Add(req);

        Console.WriteLine("\n===== Request Processed =====");
        Console.WriteLine(req.Resident);
        Console.WriteLine(req);
        Console.WriteLine($"Urgency Score: {req.CalculateUrgencyScore():F2}");
    }

    public void ShowSummary()
    {
        Console.WriteLine("\n===== Summary of Resolved Requests =====");
        foreach (var req in resolved)
        {
            Console.WriteLine($"{req.Resident.Name} - {req.RequestType} | Urgency Score: {req.CalculateUrgencyScore():F2}");
        }

        if (resolved.Any())
        {
            var highest = resolved.OrderByDescending(r => r.CalculateUrgencyScore()).First();
            Console.WriteLine($"\nHighest Urgency Request: {highest.Resident.Name} - {highest.RequestType} | Score: {highest.CalculateUrgencyScore():F2}");
        }
    }
}
