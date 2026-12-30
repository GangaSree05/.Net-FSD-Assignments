using EquipWatch.Interfaces;
using EquipWatch.Models;

namespace EquipWatch.Observers;

public class FailingObserver : IEquipmentObserver
{
    public string ObserverName => "FailingObserver";

    public void Update(EquipmentNotification notification)
    {
        throw new Exception("Simulated observer failure!");
    }
}