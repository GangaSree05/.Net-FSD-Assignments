using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public class MaintenanceTeam : IEquipmentObserver
{
    public string ObserverName => "Maintenance";

    public void Update(EquipmentNotification notification)
    {
        if (notification.NewStatus == "Warning" ||
            notification.NewStatus == "Stopped")
        {
            Console.WriteLine(
                $"[MAINTENANCE ALERT] {notification.EquipmentName} " +
                $"({notification.EquipmentId}) changed from " +
                $"{notification.PreviousStatus} to {notification.NewStatus}");
        }
    }
}