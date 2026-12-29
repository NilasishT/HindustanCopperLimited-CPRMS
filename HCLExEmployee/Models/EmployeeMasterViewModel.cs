using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HCLExEmployee.Models
{
    public class EmployeeMasterViewModel
    {
        public int pk_intExEmployeeId_Self { get; set; }
        public int fk_intAgeBand_Self { get; set; }
        public string strAgeBand_Self { get; set; }
        public int fk_InsuranceSlabId_Self { get; set; }
        public string strInsuranceSlabId_Self { get; set; }
        public int fk_OfficeMasterId_Self { get; set; }
        public int fk_intEmpGradeId { get; set; }
        public string strExEmployeeGrade_Self { get; set; }
        public string strOfficeCode_Self { get; set; }
        public string strEmployeeCode_Self { get; set; }
        
        public string strBeneficiaryName_Self { get; set; }
        public string strRelation_Self { get; set; }
        public string strSex_Self { get; set; }
        public DateTime? dtDOB_Self { get; set; }
        public DateTime? dtRetirementDate { get; set; }
        public int intAge_Self { get; set; }
        public DateTime? dtAsOnDate_Self { get; set; }
        public string strEmail_Self { get; set; }
        public string strMobile_Self { get; set; }
        public bool IsApprovedAdmin_Self { get; set; }
        public DateTime? dtRegistrationApprovedDate_Self { get; set; }
        public string strRemarks_Self { get; set; }
        public bool IsDeath_Self { get; set; }
        public bool IsActive_Self { get; set; }
        public DateTime? dtEntryDate_Self { get; set; }
        public DateTime? dtUpdatedate_Self { get; set; }

        public int pk_intExEmployeeId_Spouse { get; set; }
        public int fk_intAgeBand_Spouse { get; set; }
        public string strAgeBand_Spouse { get; set; }
        public int fk_InsuranceSlabId_Spouse { get; set; }
        public string strInsuranceSlabId_Spouse { get; set; }
        public int fk_OfficeMasterId_Spouse { get; set; }
        public string strOfficeCode_Spouse { get; set; }
        public string strEmployeeCode_Spouse { get; set; }
        public string strExEmployeeGrade_Spouse { get; set; }
        public string strBeneficiaryName_Spouse { get; set; }
        public string strRelation_Spouse { get; set; }
        public string strSex_Spouse { get; set; }
        public DateTime? dtDOB_Spouse { get; set; }
        public int intAge_Spouse { get; set; }
        public DateTime? dtAsOnDate_Spouse { get; set; }
        public string strEmail_Spouse { get; set; }
        public string strMobile_Spouse { get; set; }
        public bool IsApprovedAdmin_Spouse { get; set; }
        public DateTime? dtRegistrationApprovedDate_Spouse { get; set; }
        public string strRemarks_Spouse { get; set; }
        public bool IsDeath_Spouse { get; set; }
        public bool IsActive_Spouse { get; set; }
        public DateTime? dtEntryDate_Spouse { get; set; }
        public DateTime? dtUpdatedate_Spouse { get; set; }
    }
}