using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace HCLExEmployee.Models
{
    public class tbl_userMenu
    {

        [Key]
        public int pk_intUserMenuId { get; set; }
        public int fk_intUserId { get; set; }
        public int fk_intMenuId { get; set; }
        public int? bitViewRight { get; set; }
        public int? bitCreateRight { get; set; }
        public int? bitEditRight { get; set; }
        public int? bitDeleteRight { get; set; }
        public int? bitApprovalRight { get; set; }
    }
}