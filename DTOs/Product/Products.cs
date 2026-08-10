using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace Syncortex.EdTech.DTOs.Product;

public partial class ProductsDTO
{
    public int id { get; set; } 

    public int MemberID { get; set; }

    public int CategoryID { get; set; }

    public string? ProductName { get; set; }

    public string? Description { get; set; }

    public List<string?> ProductGalleryImages{ get; set; }
    public string? MainProductImage {  get; set; }  

    public decimal? Price { get; set; }

    public int Quantity { get; set; }

    public DateTime? CreatedOn { get; set; }

    public bool IsActive { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? CategoryName { get; set; }
    public string? MemberName { get; set; }
    public string? Unit { get; set; }
    
}
public class ProductCreateDTO
{
    public int id { get; set; }

    public int MemberID { get; set; }

    public int CategoryID { get; set; }

    public string? ProductName { get; set; }

    public string? Description { get; set; }

    public IFormFile? MainProductImage { get; set; }
    public List<IFormFile>? ProductGalleryImage { get; set; }
    //public List<IFormFile>? ProductGalleryImageForEdit { get; set; }

    public decimal? Price { get; set; }

    public int Quantity { get; set; }

    public DateTime? CreatedOn { get; set; }

    public bool IsActive { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? CategoryName { get; set; }
    public string? MemberName { get; set; }
    public string? Unit {  get; set; }   
}

public class Orders
{
   
    public string CustomerName { get; set; }

    public string? Address { get; set; }

    public string? Mobile { get; set; }

    public string? Email { get; set; }

    public DateTime CreatedOn { get; set; }
    public List<ProductDTO> Products { get; set; }
    public string? Status { get; set; }
}
public class ProductDTO
{
    public int ProductId { get; set; }
  //  public string ProductName { get; set; }
    public int? Quantity { get; set; }
   // public decimal Price { get; set; }
}
