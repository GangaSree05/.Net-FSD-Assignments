using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public class AuditDepartment : IEquipmentObserver
{
    public string ObserverName => "Audit";

    private readonly List<EquipmentNotification> auditHistory = new();

    public void Update(EquipmentNotification notification)
    {
        auditHistory.Add(notification);

        Console.WriteLine(
            $"[AUDIT] Status change recorded for " +
            $"{notification.EquipmentId}");
    }

    public void DisplayHistory()
    {
        Console.WriteLine("\n========== AUDIT HISTORY ==========");

        if (auditHistory.Count == 0)
        {
            Console.WriteLine("No audit records available.");
            return;
        }

        foreach (var record in auditHistory)
        {
            Console.WriteLine(
                $"Equipment: {record.EquipmentName} ({record.EquipmentId})");

            Console.WriteLine(
                $"Previous Status: {record.PreviousStatus}");

            Console.WriteLine(
                $"New Status: {record.NewStatus}");

            Console.WriteLine(
                $"Timestamp: {record.EventTimestamp}");

            Console.WriteLine("----------------------------------");
        }
    }
}