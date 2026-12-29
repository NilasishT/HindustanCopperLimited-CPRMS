using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;


namespace HCLExEmployee.Models
{
    public class tbl_mstExEmployeeGrade
    {
        [Key]
       public int pk_intEmpGradeId { get; set; }
       public string strGrade { get; set; }
    }
}