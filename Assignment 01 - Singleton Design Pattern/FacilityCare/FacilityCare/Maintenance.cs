using System;
using System.Collections.Generic;
using System.Text;

namespace FacilityCare;

public class Maintenance
{
    private readonly FacilityConfiguration config =
        FacilityConfiguration.Instance;

    public void DisplayStatus()
    {
        Console.WriteLine("\n--- Maintenance Module ---");

        Console.WriteLine($"Maintenance Mode: {config.MaintenanceMode}");
    }

    public void ChangeMaintenanceMode(bool status)
    {
        config.UpdateMaintenanceMode(status);
    }
}