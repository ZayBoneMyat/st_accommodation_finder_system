using System;
using System.Collections.Generic;
using System.Text;
namespace AccommodationFinderSystem;

internal class PropertyDt
{
    public int PropertyId { get; set; }

    public string PropertyName { get; set; } = null!;

    public string LocationName { get; set; } = null!;

    public string RoomTypeName { get; set; } = null!;

    public string UserName { get; set; } = null!;

    public decimal MonthlyRent { get; set; }

    public int AvailableRoom { get; set; }
}