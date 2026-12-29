using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace HCLExEmployee.Models
{
    public class tbl_mstBIDR
    {
        [Key]
        public int pk_intBIDRId { get; set; }
        public string strBIDRName { get; set; }
        [Required(ErrorMessage ="Start date is Required")]
        public DateTime? dtStartDate { get; set; }
        [Required(ErrorMessage = "End date is Required")]
        public DateTime? dtEndDate { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? dtEntryDate { get; set; }
        public DateTime? dtUpdateDate { get; set; }
    }
}