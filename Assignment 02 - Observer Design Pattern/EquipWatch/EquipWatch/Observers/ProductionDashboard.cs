using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public class ProductionDashboard : IEquipmentObserver
{
    public string ObserverName => "Dashboard";

    public void Update(EquipmentNotification notification)
    {
        Console.WriteLine(
            $"[DASHBOARD] {notification.EquipmentName} " +
            $"({notification.EquipmentId}) : " +
            $"{notification.PreviousStatus} -> {notification.NewStatus}");
    }
}