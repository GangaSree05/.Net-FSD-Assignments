using System;
using System.Collections.Generic;
using System.Text;

namespace FacilityCare;

public class VisitorManagement
{
    private readonly FacilityConfiguration config =
        FacilityConfiguration.Instance;

    public void DisplayStatus()
    {
        Console.WriteLine("\n--- Visitor Management ---");

        Console.WriteLine($"Maximum Capacity: {config.MaximumVisitorCapacity}");

        if (config.MaintenanceMode)
            Console.WriteLine("New visitor registration: Unavailable");
        else
            Console.WriteLine("New visitor registration: Available");
    }
}