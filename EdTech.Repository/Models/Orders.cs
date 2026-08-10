using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Syncortex.EdTech.Repository.Models;

public partial class Orders
{
    public int id { get; set; } 

    public int ProdcutId { get; set; }

    public string CustomerName { get; set; }

    public string? Address { get; set; }

    public string? Mobile { get; set; }

    public string? Email { get; set; }

    public DateTime CreatedOn { get; set; }

    public bool IsActive { get; set; }
    public int? Quantity { get; set; }
    public string Status { get; set; }

}
