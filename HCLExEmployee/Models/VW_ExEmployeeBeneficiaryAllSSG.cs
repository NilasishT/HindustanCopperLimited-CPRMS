using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace HCLExEmployee.Models
{
    public class VW_ExEmployeeBeneficiaryAllSSG
    {
        [Key]
        public int pk_intExEmployeeId { get; set; }
        public int fk_intAgeBand { get; set; }
        public string strAgeBand { get; set; }
        public string strOfficeName { get; set; }
        public string strOfficeCode { get; set; }
        public int fk_InsuranceSlabId { get; set; }
        public int fk_OfficeMasterId { get; set; }
        public string strEmployeeCode { get; set; }
        public string strExEmployeeGrade { get; set; }
        public string strBeneficiaryName { get; set; }
        public string strRelation { get; set; }
        public string strSex { get; set; }
        public DateTime? dtDOB { get; set; }
        public int intAge { get; set; }
        public DateTime? dtAsOnDate { get; set; }
        public string strEmail { get; set; }
        public string strMobile { get; set; }
        public DateTime? dtUpdatedate { get; set; }
        public string strLastOffice { get; set; }
        public string strLastDesignation { get; set; }
        public string strFileUploadservicecertificate { get; set; }
        public string strFileUploadLifeCertificate { get; set; }
        public string strFileUploadDeathCertificateofEmployee { get; set; }
        public string strFileUploadDeathCertificateofSpouse { get; set; }
        public string strPANNoEmployee { get; set; }
        public string strFileUploadPANNoEmployee { get; set; }
        public string strPANNoBeneficiary { get; set; }
        public string strFileUploadPANNoBeneficiary { get; set; }
        public string strAadharNoEmployee { get; set; }
        public string strFileUploadAadharNoEmployee { get; set; }
        public string strAadharNoBeneficiary { get; set; }
        public string strFileUploadAadharNoBeneficiary { get; set; }
        public string strPermanentAddress { get; set; }
        public string strPresentAddress { get; set; }
        public string strFileUploadImageEmployee { get; set; }
        public string strFileUploadImageBeneficiary { get; set; }
        public string strAccountHolderName { get; set; }
        public string strAccountNumber { get; set; }
        public string strBankName { get; set; }
        public string strBankBranchAddresswithPIN { get; set; }
        public string strIFSCCode { get; set; }
        public string strFileUploadCancelledCheque { get; set; }
        public string strFileUploadECSMandate { get; set; }
        public bool? IsSeparated { get; set; }
        public bool? IsAdminApproved { get; set; }
        public bool? IsEmployeeExpired { get; set; }
        public bool? IsSpouseExpired { get; set; }
        public string strEmailOTP { get; set; }
        public string strPassword { get; set; }
        public string strRemarks { get; set; }
        public DateTime? dtRegistrationApprovedDate { get; set; }
        public string strVerify { get; set; }
        public string strbidrname { get; set; }
        public string strfinyear { get; set; }
        public int fk_finyearid { get; set; }
        public int fk_intbidrid { get; set; }
        public string strEmployeeName { get; set; }
        public string strSpouseName { get; set; }
        public int fk_intEmpBeneficiaryId { get; set; }
        public int fk_intSpBeneficiaryId { get; set; }
        public string strNomineeName { get; set; }
        public string strHealthCardNo { get; set; }
        public bool IsActive { get; set; }
        public DateTime? dtEntryDate { get; set; }
        public string strPremiumStatus { get; set; }
        public int? intYearOfSeparation { get; set; }
        public int? intYearOfRetirement { get; set; }
        public int inttotalpremiumamount { get; set; }
        public int intbeneficiaryfullpremium { get; set; }
        public int intfebruarypremium { get; set; }
        public int intmarchpremium { get; set; }
        public int intaprilpremium { get; set; }
        public int intmaypremium { get; set; }
        public int intjunepremium { get; set; }
        public int intjulypremium { get; set; }
        public int intaugustpremium { get; set; }
        public int intseptemberpremium { get; set; }
        public int intoctoberpremium { get; set; }
        public int intnovemberpremium { get; set; }
        public int intdecemberpremium { get; set; }
        public int intjanuarypremium { get; set; }
        public DateTime? dtstartdate { get; set; }
        public DateTime? dtenddate { get; set; }
        public DateTime? dtPaymentOptDate { get; set; }
        public DateTime? dtRetirementDate { get; set; }
        public string strFileUploadLifeCertificateBeneficiary { get; set; }

    }
}