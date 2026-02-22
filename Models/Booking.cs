using System;
using System.Collections.Generic;

namespace TravelManagementApp.Models;

public partial class Booking
{
    public int Bookingid { get; set; }

    public int Tripid { get; set; }

    public int Customerid { get; set; }

    public DateOnly Bookingdate { get; set; }

    public string Status { get; set; } = null!;

    public virtual Customer Customer { get; set; } = null!;

    public virtual Trip Trip { get; set; } = null!;
}
