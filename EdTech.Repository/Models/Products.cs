using System;
using System.Collections.Generic;

namespace Syncortex.EdTech.Repository.Models;

public partial class Products
{
    public int id { get; set; } 

    public int MemberID { get; set; }

    public int CategoryID { get; set; }

    public string? ProductName { get; set; }

    public string? Description { get; set; }

    public string? ProductGalleryImageName { get; set; }

    public decimal Price { get; set; }

    public int Quantity { get; set; }

    public DateTime? CreatedOn { get; set; }

    public bool IsActive { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? Unit {  get; set; }
    public string? MainProductImageName { get; set; }
}
