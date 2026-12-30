using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Services;

public class EquipmentMonitor
{
    private readonly Dictionary<string, Equipment> equipmentList = new();

    private readonly Dictionary<string, List<IEquipmentObserver>>
        subscriptions = new();

    private readonly string[] validStatuses =
    {
        "Running",
        "Warning",
        "Stopped",
        "Under Maintenance"
    };

    public EquipmentMonitor()
    {
        equipmentList.Add(
            "EQ101",
            new Equipment("EQ101", "Hydraulic Press", "Running"));

        equipmentList.Add(
            "EQ102",
            new Equipment("EQ102", "Packaging Conveyor", "Running"));
    }

    public void Subscribe(string equipmentId, IEquipmentObserver observer)
    {
        if (!equipmentList.ContainsKey(equipmentId))
        {
            Console.WriteLine("Invalid equipment ID.");
            return;
        }

        if (!subscriptions.ContainsKey(equipmentId))
        {
            subscriptions[equipmentId] = new List<IEquipmentObserver>();
        }

        if (subscriptions[equipmentId].Any(
            o => o.ObserverName == observer.ObserverName))
        {
            Console.WriteLine("Observer is already subscribed.");
            return;
        }

        subscriptions[equipmentId].Add(observer);

        Console.WriteLine(
            $"{observer.ObserverName} subscribed to {equipmentId}.");
    }

    public void Unsubscribe(string equipmentId, string observerName)
    {
        if (!subscriptions.ContainsKey(equipmentId))
        {
            Console.WriteLine("No subscriptions found for this equipment.");
            return;
        }

        var observer = subscriptions[equipmentId]
            .FirstOrDefault(o => o.ObserverName == observerName);

        if (observer == null)
        {
            Console.WriteLine("Observer is not registered.");
            return;
        }

        subscriptions[equipmentId].Remove(observer);

        Console.WriteLine(
            $"{observerName} unsubscribed from {equipmentId}.");
    }

    // Change equipment status
    public void ChangeStatus(string equipmentId, string newStatus)
    {
        if (!equipmentList.ContainsKey(equipmentId))
        {
            Console.WriteLine("Unknown equipment ID.");
            return;
        }

        newStatus = validStatuses.FirstOrDefault(
            s => s.Equals(newStatus, StringComparison.OrdinalIgnoreCase))
            ?? "";

        if (string.IsNullOrEmpty(newStatus))
        {
            Console.WriteLine("Invalid status value.");
            Console.WriteLine(
                "Valid statuses: Running, Warning, Stopped, Under Maintenance");
            return;
        }

        Equipment equipment = equipmentList[equipmentId];

        string previousStatus = equipment.Status;

        if (previousStatus == newStatus)
        {
            Console.WriteLine("Equipment status is unchanged. No notification sent.");
            return;
        }

        // Update equipment status before notifying observers
        equipment.Status = newStatus;

        Console.WriteLine(
            $"\nEquipment {equipmentId} status updated successfully.");

        EquipmentNotification notification =
            new EquipmentNotification(
                equipment.EquipmentId,
                equipment.EquipmentName,
                previousStatus,
                newStatus);

        NotifyObservers(equipmentId, notification);
    }

    // Notify all registered observers
    private void NotifyObservers(
        string equipmentId,
        EquipmentNotification notification)
    {
        if (!subscriptions.ContainsKey(equipmentId))
        {
            Console.WriteLine("No observers subscribed.");
            return;
        }

        // Create snapshot to safely iterate through subscribers
        var observers = subscriptions[equipmentId].ToList();

        foreach (var observer in observers)
        {
            try
            {
                observer.Update(notification);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"[NOTIFICATION FAILURE] {observer.ObserverName}: " +
                    $"{ex.Message}");
            }
        }
    }

    public void DisplayEquipment()
    {
        Console.WriteLine("\n========== EQUIPMENT STATUS ==========");

        foreach (var equipment in equipmentList.Values)
        {
            Console.WriteLine(
                $"{equipment.EquipmentId} | " +
                $"{equipment.EquipmentName} | " +
                $"{equipment.Status}");
        }
    }
    public void DisplaySubscriptions()
    {
        Console.WriteLine("\n========== SUBSCRIPTIONS ==========");

        foreach (var equipment in equipmentList.Values)
        {
            Console.WriteLine(
                $"\n{equipment.EquipmentId} - {equipment.EquipmentName}");

            if (!subscriptions.ContainsKey(equipment.EquipmentId) ||
                subscriptions[equipment.EquipmentId].Count == 0)
            {
                Console.WriteLine("No subscribers.");
                continue;
            }

            foreach (var observer in subscriptions[equipment.EquipmentId])
            {
                Console.WriteLine($"- {observer.ObserverName}");
            }
        }
    }
}