using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
//System.ComponentModel.DataAnnotations.Schema;


namespace HCLExEmployee.Models
{
    public class tbl_mstExEmployee_Beneficiary
    {
        [Key]
        public int pk_intExEmployeeId { get; set; }
        //[Required(ErrorMessage ="This Field is Required")]
        public int? fk_intAgeBand { get; set; }
        public int? fk_InsuranceSlabId { get; set; }
        [Required(ErrorMessage = "Office Code is Required")]
        public int? fk_OfficeMasterId { get; set; }
        public int? fk_intEmpGradeId { get; set; }
        [Required(ErrorMessage = "Last Designation is Required")]
        public string  strLastDesignation { get; set; }
        [Required(ErrorMessage = "Employee Code is Required")]
        public string strEmployeeCode { get; set; }
        [Required(ErrorMessage = "Name is Required")]
        public string strExEmployeeGrade { get; set; }

        [Required(ErrorMessage = "This Field is Required")]
        public string strBeneficiaryName { get; set; }
        [Required(ErrorMessage = "Relation  is Required")]
        public string strRelation { get; set; }
        [Required(ErrorMessage = "This Field is Required")]
        public string strSex { get; set; }
        [Required(ErrorMessage = "This Field is Required")]
        public DateTime dtDOB { get; set; }
        [Required(ErrorMessage = "Age is Required")]
        public int intAge { get; set; }
       // [Column(TypeName = "datetime2")]
        public DateTime? dtAsOnDate { get; set; }
        [Required(ErrorMessage = "Email is Required")]
        public string strEmail { get; set; }
        [Required(ErrorMessage = "Mobile No. is Required")]
        public string strMobile { get; set; }
        public string strExEmployeeOld_NewStatus { get; set; }
        
        //public bool? IsApprovedAdmin { get; set; }
        //public DateTime? dtRegistrationApprovedDate { get; set; }
        // public string strRemarks { get; set; }
        //public bool? IsDeath { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? dtEntryDate { get; set; }
        public DateTime? dtUpdatedate { get; set; }
        public DateTime? dtRetirementDate { get; set; }
    }
}