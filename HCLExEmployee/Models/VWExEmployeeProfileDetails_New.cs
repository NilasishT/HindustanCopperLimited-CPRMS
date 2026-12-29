using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace HCLExEmployee.Models
{
    public class VWExEmployeeProfileDetails_New
    {
        [Key]
        public int pk_intEmployeeId { get; set; }
        public int fk_intEmpBeneficiaryId { get; set; }
        public int fk_intSpBeneficiaryId { get; set; }
        public int fk_intOfficeMasterId { get; set; }
        public string strEmployeeCode { get; set; }
        public string strEmployeeName { get; set; }
        public string strSpouseName { get; set; }
        public string strLastOffice { get; set; }
        public string strLastDesignation { get; set; }
        public string strMobile { get; set; }
        public string strEmail { get; set; }
        public bool IsEmployeeExpired { get; set; }
        public bool IsSpouseExpired { get; set; }
        public string strPremiumStatus { get; set; }
        public DateTime? dtPaymentOptDate { get; set; }
        public string strPANNoEmployee { get; set; }
        public string strFileUploadPANNoEmployee { get; set; }
        public string strPANNoBeneficiary { get; set; }
        public string strPermanentAddress { get; set; }
        public string strPresentAddress { get; set; }
        public bool IsAdminApproved { get; set; }
        public bool IsActive { get; set; }
        public DateTime? dtRegistrationApprovedDate { get; set; }
        public string strOfficeName { get; set; }
        public string strOfficeCode { get; set; }
        public DateTime? dtEntryDate { get; set; }
        public DateTime? dtUpdateDate { get; set; }

    }
}