using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HCLExEmployee.Models
{
    public class tbl_EmployeeInsuranceTransaction
    {
        [Key]
        public int pk_intEmployeeInsuranceId { get; set; }
        //public int fk_intExEmployeeBeneficiaryId { get; set; }
        public int fk_intEmployeeProfileId { get; set; }
        public int fk_intOfficeId { get; set; }
        public int fk_AgeBandEmp { get; set; }
        public int fk_AgeBandSpouse { get; set; }
        public int fk_intFinYearId { get; set; }
        public int fk_intInsuranceIdEmp { get; set; }
        public int fk_intInsuranceIdSpouse { get; set; }
        public int intAgeExEmployee { get; set; }
        public int intAgeSpouse { get; set; }
        
        public string strEmployeeCode { get; set; }
        public int intPremiumAmountEmp { get; set; }
        public int intPremiumAmountSpouse { get; set; }
        public int intPremiumAmountTotal { get; set; }
        public string strRemarks { get; set; }        
        public bool? IsPaid { get; set; }
        public bool? IsAdminApproved { get; set; }
        public bool IsActive { get; set; }        
        public DateTime? dtEntryDate { get; set; }
        public DateTime? dtUpdateDate { get; set; }
        public DateTime? dtAdminApprovedDate { get; set; }
    }
}