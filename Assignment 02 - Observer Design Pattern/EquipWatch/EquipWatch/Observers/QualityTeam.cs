using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public class QualityTeam : IEquipmentObserver
{
    public string ObserverName => "Quality";

    public void Update(EquipmentNotification notification)
    {
        Console.WriteLine(
            $"[QUALITY TEAM] Received equipment update: " +
            $"{notification.EquipmentName} is now " +
            $"{notification.NewStatus}");
    }
}