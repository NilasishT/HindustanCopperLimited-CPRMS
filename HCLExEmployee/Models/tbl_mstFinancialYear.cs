using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace HCLExEmployee.Models
{
    public class tbl_mstFinancialYear
    {
        [Key]
        public int pk_intFinYearId { get; set; }
        public string strFinYear { get; set; }
        public int intStartYear { get; set; }
        public int intEndYear { get; set; }
        public bool IsActive { get; set; }
        public DateTime? dtEntryDate { get; set; }
        public DateTime? dtUpdateDate { get; set; }
    }
}