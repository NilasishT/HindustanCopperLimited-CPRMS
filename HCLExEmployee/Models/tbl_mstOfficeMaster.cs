using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace HCLExEmployee.Models
{
    public class tbl_mstOfficeMaster
    {
        [Key]
        public int pk_intOfficeId { get; set; }
        public string strOfficeName { get; set; }
        public string strOfficeCode { get; set; }
        public Boolean IsActive { get; set; }
        public DateTime? dtEntryDate { get; set; }
        public DateTime? dtUpdateDate { get; set; }
    }
}