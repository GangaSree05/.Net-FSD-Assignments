using EquipWatch.Observers;
using EquipWatch.Services;

namespace EquipWatch;

class Program
{
    static void Main(string[] args)
    {
        EquipmentMonitor monitor = new EquipmentMonitor();

        // Create observers
        MaintenanceTeam maintenance = new MaintenanceTeam();

        ProductionDashboard dashboard = new ProductionDashboard();

        AuditDepartment audit = new AuditDepartment();

        QualityTeam quality = new QualityTeam();

        FailingObserver failing = new FailingObserver();

        // Initial subscriptions
        monitor.Subscribe("EQ101", maintenance);
        monitor.Subscribe("EQ101", dashboard);
        monitor.Subscribe("EQ101", audit);

        monitor.Subscribe("EQ102", dashboard);

        int choice;

        do
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("          EQUIPWATCH SYSTEM");
            Console.WriteLine("======================================");

            Console.WriteLine("1. Display Equipment Statuses");
            Console.WriteLine("2. Subscribe Observer");
            Console.WriteLine("3. Unsubscribe Observer");
            Console.WriteLine("4. Change Equipment Status");
            Console.WriteLine("5. Display Subscriptions");
            Console.WriteLine("6. Display Audit History");
            Console.WriteLine("7. Demonstrate Observer Failure");
            Console.WriteLine("8. Exit");

            Console.Write("\nEnter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Enter a valid menu option.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    monitor.DisplayEquipment();
                    break;

                case 2:
                    Console.Write("Enter Equipment ID: ");
                    string subId = Console.ReadLine() ?? "";

                    Console.WriteLine(
                        "1. Maintenance\n2. Dashboard\n3. Audit\n4. Quality");

                    Console.Write("Select Observer: ");

                    if (!int.TryParse(Console.ReadLine(), out int subChoice))
                    {
                        Console.WriteLine("Invalid observer selection.");
                        break;
                    }

                    switch (subChoice)
                    {
                        case 1:
                            monitor.Subscribe(subId, maintenance);
                            break;

                        case 2:
                            monitor.Subscribe(subId, dashboard);
                            break;

                        case 3:
                            monitor.Subscribe(subId, audit);
                            break;

                        case 4:
                            monitor.Subscribe(subId, quality);
                            break;

                        default:
                            Console.WriteLine("Invalid observer selection.");
                            break;
                    }
                    break;

                case 3:
                    Console.Write("Enter Equipment ID: ");
                    string unsubId = Console.ReadLine() ?? "";

                    Console.WriteLine(
                        "Maintenance | Dashboard | Audit | Quality | FailingObserver");

                    Console.Write("Enter Observer Name: ");
                    string observerName = Console.ReadLine() ?? "";

                    monitor.Unsubscribe(unsubId, observerName);
                    break;

                case 4:
                    Console.Write("Enter Equipment ID: ");
                    string equipmentId = Console.ReadLine() ?? "";

                    Console.Write("Enter New Status: ");
                    string status = Console.ReadLine() ?? "";

                    monitor.ChangeStatus(equipmentId, status);
                    break;

                case 5:
                    monitor.DisplaySubscriptions();
                    break;

                case 6:
                    audit.DisplayHistory();
                    break;

                case 7:
                    Console.WriteLine(
                        "\nDemonstrating observer failure handling...");

                    monitor.Subscribe("EQ101", failing);
                    monitor.Subscribe("EQ101", quality);

                    Console.WriteLine(
                        "Changing EQ101 status to trigger notifications.");

                    monitor.ChangeStatus("EQ101", "Running");

                    break;

                case 8:
                    Console.WriteLine("Exiting EquipWatch. Thank you!");
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

        } while (choice != 8);
    }
}