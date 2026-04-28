using System;
using System.Collections.Generic;
using System.Text;

namespace SectionBQuestion1.Helpers
{
    internal class UtilitiesManager
    {
        public void DisplayRequestDetails(ServiceRequest request, Resident resident)
        {
            Console.WriteLine($"Resident Name: {resident.Name}");
            Console.WriteLine($"Service Type: {request.RequestType}");
            Console.WriteLine($"Urgency Score: {request.PriorityLevel * request.SeverityLevel}");
            Console.WriteLine($"Adjusted Resolution Time: {request.ResolutionTime} hours");
            Console.WriteLine($"Household Impact Score: {resident.UtilityUsage * (request.SeverityLevel/10.0)}");
        }
    }
}
