using System;
using System.Collections.Generic;
using System.Text;

using EquipWatch.Models;

namespace EquipWatch.Interfaces;

public interface IEquipmentObserver
{
    string ObserverName { get; }

    void Update(EquipmentNotification notification);
}