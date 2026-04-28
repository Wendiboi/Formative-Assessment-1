using System;
using System.Collections.Generic;
using System.Linq;
using SectionBQuestion1.Helpers;


var residents = new List<Resident>();
var serviceRequests = new List<ServiceRequest>();
var completedRequests = new List<ServiceRequest>();
var utilitiesManager = new UtilitiesManager();

Console.WriteLine("--- Welcome to Emfuleni Municipality Service Desk ---");
Console.Write("How many residents do you want to register? ");
var residentCount = int.Parse(Console.ReadLine() ?? "0");

for (int i = 0; i < residentCount; i++)
{
    var resident = new Resident();
    Console.WriteLine($"\n--- Resident {i + 1} ---");
    Console.Write("Name: ");
    resident.Name = Console.ReadLine() ?? string.Empty;
    Console.Write("Address: ");
    resident.Address = Console.ReadLine() ?? string.Empty;
    Console.Write("Account Number: ");
    resident.AccountNumber = Console.ReadLine() ?? string.Empty;
    Console.Write("Monthly Utility Usage (kWh or liters): ");
    resident.UtilityUsage = int.Parse(Console.ReadLine() ?? "0");
    residents.Add(resident);
}

Console.Write("\nHow many service requests do you want to log? ");
var requestCount = int.Parse(Console.ReadLine() ?? "0");

for (int i = 0; i < requestCount; i++)
{
    var serviceRequest = new ServiceRequest();
    Console.WriteLine($"\n--- Service Request {i + 1} ---");
    Console.Write($"Select resident by number (1 to {residentCount}): ");
    serviceRequest.ResidentId = int.Parse(Console.ReadLine() ?? "0");
    Console.Write("Request Type (e.g. Water Outage, Burst Pipe): ");
    serviceRequest.RequestType = Console.ReadLine() ?? string.Empty;
    Console.Write("Priority Level (1-5): ");
    serviceRequest.PriorityLevel = int.Parse(Console.ReadLine() ?? "0");
    Console.Write("Severity Level (1-10): ");
    serviceRequest.SeverityLevel = int.Parse(Console.ReadLine() ?? "0");
    Console.Write("Estimated Resolution Time Hours: ");
    serviceRequest.ResolutionTime = int.Parse(Console.ReadLine() ?? "0");
    serviceRequests.Add(serviceRequest);
}

while(serviceRequests.Count > 0)
{
    Console.Write($"\nEnter the Service Request number to process (1 to {serviceRequests.Count}): ");

    if (int.TryParse(Console.ReadLine(), out int requestNumber) && requestNumber > 0 && requestNumber <= serviceRequests.Count)
    {
        var selectedRequest = serviceRequests[requestNumber - 1];
        var resident = residents[selectedRequest.ResidentId - 1];
        Console.Write($"\nEnter final resolution time for '{selectedRequest.RequestType}' (hours): ");
        var finalResolutionTime = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine("\n--- Service Report ---");
        selectedRequest.ResolutionTime = finalResolutionTime;
        utilitiesManager.DisplayRequestDetails(selectedRequest, resident);
        completedRequests.Add(selectedRequest);
        serviceRequests.Remove(selectedRequest);
    }
    else
    {
        Console.WriteLine("Invalid Service Request number.");
    }
}

Console.WriteLine("\n--- FINAL MUNICIPALITY SUMMARY ---");
var sortedCompletedRequests = completedRequests.OrderByDescending(r => r.PriorityLevel * r.SeverityLevel).ToList();

for (var i = 0; i < sortedCompletedRequests.Count; i++)
{
    if (i == 0) Console.WriteLine("Highest Priority Issue:");
    var request = sortedCompletedRequests[i];
    var resident = residents[request.ResidentId - 1];
    utilitiesManager.DisplayRequestDetails(request, resident);
    Console.WriteLine();
}

Console.WriteLine("\nThank you for using the Emfuleni Municipality Service Desk.");