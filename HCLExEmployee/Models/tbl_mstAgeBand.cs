using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace HCLExEmployee.Models
{
    public class tbl_mstAgeBand
    {
        [Key]
        public int pk_AgeBand { get; set; }
        public string strAgeBand { get; set; }
        public int intUpperAge { get; set; }
        public int intLowerAge { get; set; }
        public bool IsActive { get; set; }
        public DateTime? dtEntryDate { get; set; }
        public DateTime? dtUpdateDate { get; set; }
    }
}