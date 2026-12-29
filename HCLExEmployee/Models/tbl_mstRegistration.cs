using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace HCLExEmployee.Models
{
    public class tbl_mstRegistration
    {
        [Key]
        public int pk_intRegistrationId { get; set; }
        public string strRegistrationReferanceNo { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(200, ErrorMessage = "Max Length 200")]
        public string strFullName { get; set; }
        public string strAddress { get; set; }
        [RegularExpression("^[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,6}$", ErrorMessage = "E-mail is not valid")]
        [Required(ErrorMessage = "Email is required")]
        [MaxLength(200, ErrorMessage = "Max Length 200")]
        public string strEmail { get; set; }
        [Required(ErrorMessage = "Mobile Number is required")]
        //[StringLength(10, MinimumLength = 10, ErrorMessage = "Minimum and Max Length 10")]
       // [RegularExpression("([0-9]+)", ErrorMessage = "Please enter valid Number")]
        public string strPhoneNumber { get; set; }
        public string strMessage { get; set; }
        public DateTime? dtRegistrationDate { get; set; }
        public DateTime? dtEntryDate { get; set; }
        public DateTime? dtUpdateDate { get; set; }
        public Boolean isActive { get; set; }
        public string strAdminReply { get; set; }
        public string strAdminReplyStatus { get; set; }
    }
}