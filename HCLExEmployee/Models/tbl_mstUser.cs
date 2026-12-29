using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace HCLExEmployee.Models
{
    public class tbl_mstUser
    {
        [Key]
        public int pk_intUserId { get; set; }
        [Display(Name = "User Name")]
        public string strUserName { get; set; }
        public string strUserId { get; set; }
        public string strUserPwd { get; set; }
        public string strDesignation { get; set; }
        public string strEmail { get; set; }
        public Nullable<int> intViewOrder { get; set; }
        public string strUserType { get; set; }
        public Nullable<System.DateTime> dtAddDate { get; set; }
        public bool bitIsActive { get; set; }
    }
}