using System;
using System.Collections.Generic;

namespace TravelManagementApp.Models;

public partial class Customer
{
    public int Customerid { get; set; }

    public string Code { get; set; } = null!;

    public string Fullname { get; set; } = null!;

    public string? Email { get; set; }

    public int? Age { get; set; }

    public string Password { get; set; } = null!;

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
