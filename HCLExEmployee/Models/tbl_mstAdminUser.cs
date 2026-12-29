using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.Entity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCLExEmployee.Models
{
    public class tbl_mstAdminUser
    {
        [Key]
        [System.ComponentModel.DataAnnotations.Schema.DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int pk_intAdminId { get; set; }
        public int? fk_intOfficeMaster { get; set; }

        [Required(ErrorMessage = "User Name is required")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{6,20}$", ErrorMessage = "Minimum 6 Max 20 characters Only Alphabets and Numbers allowed.")]
        public string strAdminUserName { get; set; }
        public string strUserId { get; set; }
        
        public string strAdminUserEmail { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)\S{6,20}$", ErrorMessage = "Minimum 6 Max 20 characters atleast 1 Alphabet, 1 Number and 1 Special Character and avoid space")]
        public string strAdminUserPwd { get; set; }
        [Required]
        public string strDesignation { get; set; }
        [Required]
        public string strUserType { get; set; }
        public string strOfficeName { get; set; }

        [Required]
        public string strMenuRightID { get; set; }
        [DefaultValue(true)]
        public Boolean IsActive { get; set; }
        public DateTime? dtEntryDate { get; set; }
        public DateTime? dtUpdateDate { get; set; }
    }
}