using FacilityCare;

class Program
{
    static void Main(string[] args)
    {
        FacilityConfiguration config = FacilityConfiguration.Instance;

        VisitorManagement visitor = new VisitorManagement();
        Maintenance maintenance = new Maintenance();
        Security security = new Security();

        while (true)
        {
            Console.WriteLine("\n===== FACILITY CARE =====");
            Console.WriteLine("1. Display Facility Configuration");
            Console.WriteLine("2. Change Visitor Capacity");
            Console.WriteLine("3. Enable/Disable Maintenance Mode");
            Console.WriteLine("4. Display Visitor Management Status");
            Console.WriteLine("5. Display Security Status");
            Console.WriteLine("6. Verify Shared Instance Identity");
            Console.WriteLine("7. Exit");

            Console.Write("Enter your choice: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    config.DisplayConfiguration();
                    break;

                case "2":
                    Console.Write("Enter new visitor capacity: ");

                    if (int.TryParse(Console.ReadLine(), out int capacity))
                        config.UpdateCapacity(capacity);
                    else
                        Console.WriteLine("Please enter a valid number.");

                    break;

                case "3":
                    Console.WriteLine("1. Enable Maintenance");
                    Console.WriteLine("2. Disable Maintenance");

                    string? option = Console.ReadLine();

                    if (option == "1")
                        maintenance.ChangeMaintenanceMode(true);
                    else if (option == "2")
                        maintenance.ChangeMaintenanceMode(false);
                    else
                        Console.WriteLine("Invalid choice.");

                    break;

                case "4":
                    visitor.DisplayStatus();
                    break;

                case "5":
                    security.DisplayStatus();
                    break;

                case "6":
                    Console.WriteLine("\n--- Singleton Verification ---");

                    Console.WriteLine(
                        ReferenceEquals(config, FacilityConfiguration.Instance)
                        ? "Same instance exists."
                        : "Different instances found.");

                    Console.WriteLine(
                        ReferenceEquals(config, FacilityConfiguration.Instance)
                        ? "Visitor, Maintenance and Security use the shared configuration."
                        : "Shared instance verification failed.");

                    break;

                case "7":
                    Console.WriteLine("Exiting FacilityCare...");
                    return;

                default:
                    Console.WriteLine("Invalid menu choice. Try again.");
                    break;
            }
        }
    }
}