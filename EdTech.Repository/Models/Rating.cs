using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Syncortex.EdTech.Repository.Models
{
    public class Rating
    {
        public int ID { get; set; }
        public string? Name { get; set; }
        public string? Location { get; set; }
        public string? Star {  get; set; }   
        public string? Comments {  get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public DateTime? DeletedOn { get; set; }
        public bool? IsActive { get; set; }
        public string? ProductID { get; set; }
        public string? ReviewType { get; set; }
    }
}
