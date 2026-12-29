using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace HCLExEmployee.Models
{
    public class tbl_mstExEmployeeProfileDetails
    {

        [Key]
        public int pk_intEmployeeId { get; set; }
        public int fk_intEmpBeneficiaryId { get; set; }
        public int fk_intSpBeneficiaryId { get; set; }
        public int fk_intOfficeMasterId { get; set; }
        public string strEmployeeCode { get; set; }
        public string strEmployeeName { get; set; }
        public string strSpouseName { get; set; }
        // [Required(ErrorMessage = "This Field is Required")]
        // public string strLastOffice { get; set; }
        //[Required(ErrorMessage = "Designation is Required")]
        public string strLastDesignation { get; set; }       
        public string strMobile { get; set; }
        public string strEmail { get; set; }
        public string strEmailOTP { get; set; }
        public string strPassword { get; set; }
        public string strVerify { get; set; }
        public string strPremiumStatus { get; set; }
        
        //[Required]
        public DateTime? dtPaymentOptDate { get; set; }

        // [Required(ErrorMessage = "Service Certificate is Required")]
        public string strFileUploadservicecertificate { get; set; }
       //[Required(ErrorMessage = "Life Certificate is Required")]
        public string strFileUploadLifeCertificate { get; set; }
        public string strFileUploadDeathCertificateofEmployee { get; set; }
        public string strFileUploadDeathCertificateofSpouse { get; set; }
       // [Required(ErrorMessage = "PAN No. is Required")]
        public string strPANNoEmployee { get; set; }
        //[Required(ErrorMessage = "PAN No. Document is Required")]
        public string strFileUploadPANNoEmployee { get; set; }
       // [Required(ErrorMessage = "PAN No. is Required")]
        public string strPANNoBeneficiary { get; set; }
       //[Required(ErrorMessage = "PAN No. Document is Required")]
        public string strFileUploadPANNoBeneficiary { get; set; }
       // [Required(ErrorMessage = "Aadhar No. is Required")]
        public string strAadharNoEmployee { get; set; }
      // [Required(ErrorMessage = "Aadhar No. Document is Required")]
        public string strFileUploadAadharNoEmployee { get; set; }
        //[Required(ErrorMessage = "Aadhar No. is Required")]
        public string strAadharNoBeneficiary { get; set; }
       // [Required(ErrorMessage = "Aadhar No. Document is Required")]
        public string strFileUploadAadharNoBeneficiary { get; set; }
        //[Required(ErrorMessage = "Permanent Address is Required")]
        public string strPermanentAddress { get; set; }
        //[Required(ErrorMessage = "Present Address is Required")]
        public string strPresentAddress { get; set; }
       // [Required(ErrorMessage = "Image of Employee is Required")]
        public string strFileUploadImageEmployee { get; set; }
        //[Required(ErrorMessage = "Image of Spouse is Required")]
        public string strFileUploadImageBeneficiary { get; set; }
        //[Required(ErrorMessage = "ECS Mandate is Required")]
        public string strFileUploadECSMandate { get; set; }
        //[Required(ErrorMessage = "Bank Details is Required")]
        //public string strBankDetails { get; set; }
        //[Required(ErrorMessage = "Account Holder Name is Required")]
        public string strAccountHolderName { get; set; }
        //[Required(ErrorMessage = "Account Number is Required")]
        public string strAccountNumber { get; set; }
        //[Required(ErrorMessage = "Bank Name is Required")]
        public string strBankName { get; set; }
        //[Required(ErrorMessage = "This Field is Required")]
        public string strBankBranchAddresswithPIN { get; set; }
        //[Required(ErrorMessage = "IFSC Code is Required")]
        public string strIFSCCode { get; set; }
        //[Required(ErrorMessage = "Cancelled Cheque Document is Required")]
        public string strNomineeName { get; set; }
        
        public string strFileUploadCancelledCheque { get; set; }
        // [Required(ErrorMessage = "This Field is Required")]
        public bool? IsSeparated { get; set; }
        public int? intYearOfSeparation { get; set; }
        public int? intYearOfRetirement { get; set; }
        public string strHealthCardNo { get; set; }
        public bool? IsActive { get; set; }
        public string strRemarks { get; set; }
        public bool? IsAdminApproved { get; set; }
        [DefaultValue(false)]
        public bool IsEmployeeExpired { get; set; }
        public bool IsSpouseExpired { get; set; }

        public DateTime? dtEntryDate { get; set; }
        public DateTime? dtUpdateDate { get; set; }
        public DateTime? dtRegistrationApprovedDate { get; set; }
        public string strFileUploadLifeCertificateBeneficiary { get; set; }
    }
}