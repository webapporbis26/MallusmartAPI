using System;
using System.Collections.Generic;

namespace Syncortex.EdTech.Repository.Models;

public partial class Members
{
    public int id { get; set; }

    public string? Name { get; set; }

    public string? BusinessName { get; set; }

    public string? Place { get; set; }

    public string? District { get; set; }

    public string? Product { get; set; }

    public string? ContactNumber { get; set; }

    public string? LicenceNumber { get; set; }

    public bool? OwnProduct { get; set; }

    public DateTime? CreatedOn { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public bool? IsActive { get; set; }
    public bool? IsRegistrationOnline {get;set;}

}
