namespace FacilityCare;

public class Security
{
    private readonly FacilityConfiguration config =
        FacilityConfiguration.Instance;

    public void DisplayStatus()
    {
        Console.WriteLine("\n--- Security Module ---");

        Console.WriteLine($"Facility Name: {config.FacilityName}");
        Console.WriteLine($"Security Extension: {config.SecurityExtension}");
        Console.WriteLine($"Maintenance Mode: {(config.MaintenanceMode ? "Enabled" : "Disabled")}");
    }
}