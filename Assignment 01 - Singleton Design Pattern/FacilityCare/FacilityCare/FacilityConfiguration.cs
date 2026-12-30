namespace FacilityCare;

public sealed class FacilityConfiguration
{
    private static readonly Lazy<FacilityConfiguration> instance =
        new Lazy<FacilityConfiguration>(() => new FacilityConfiguration());

    public static FacilityConfiguration Instance => instance.Value;

    public string FacilityName { get; private set; }
    public int MaximumVisitorCapacity { get; private set; }
    public bool MaintenanceMode { get; private set; }
    public int SecurityExtension { get; private set; }

    private FacilityConfiguration()
    {
        FacilityName = "Harmony Business Park";
        MaximumVisitorCapacity = 150;
        MaintenanceMode = false;
        SecurityExtension = 101;
    }

    public void DisplayConfiguration()
    {
        Console.WriteLine("\n--- Facility Configuration ---");
        Console.WriteLine($"Facility Name: {FacilityName}");
        Console.WriteLine($"Maximum Visitor Capacity: {MaximumVisitorCapacity}");
        Console.WriteLine($"Maintenance Mode: {(MaintenanceMode ? "Enabled" : "Disabled")}");
        Console.WriteLine($"Security Extension: {SecurityExtension}");
    }

    public void UpdateCapacity(int capacity)
    {
        if (capacity < 1 || capacity > 500)
        {
            Console.WriteLine("Invalid capacity! Enter a value between 1 and 500.");
            return;
        }

        MaximumVisitorCapacity = capacity;
        Console.WriteLine("Visitor capacity updated successfully.");
    }

    public void UpdateMaintenanceMode(bool status)
    {
        MaintenanceMode = status;
        Console.WriteLine($"Maintenance mode {(status ? "Enabled" : "Disabled")}.");
    }
}