using System;
using System.Collections.Generic;
using System.Text;

namespace EquipWatch.Models;

public class Equipment
{
    public string EquipmentId { get; set; }
    public string EquipmentName { get; set; }
    public string Status { get; set; }

    public Equipment(string id, string name, string status)
    {
        EquipmentId = id;
        EquipmentName = name;
        Status = status;
    }
}