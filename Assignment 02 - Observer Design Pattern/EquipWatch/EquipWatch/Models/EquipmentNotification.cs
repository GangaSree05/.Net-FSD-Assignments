using System;
using System.Collections.Generic;
using System.Text;

namespace EquipWatch.Models;

public class EquipmentNotification
{
    public string EquipmentId { get; set; }
    public string EquipmentName { get; set; }
    public string PreviousStatus { get; set; }
    public string NewStatus { get; set; }
    public DateTime EventTimestamp { get; set; }

    public EquipmentNotification(
        string id,
        string name,
        string previousStatus,
        string newStatus)
    {
        EquipmentId = id;
        EquipmentName = name;
        PreviousStatus = previousStatus;
        NewStatus = newStatus;
        EventTimestamp = DateTime.Now;
    }
}