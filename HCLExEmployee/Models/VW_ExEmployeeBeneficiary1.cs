using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace HCLExEmployee.Models
{
    public class VW_ExEmployeeBeneficiary1
    {
        [Key]
        //PK id of Beneficiary Master Table
        public int pk_intExEmployeeId { get; set; }
        //PK id of Profile Table
        public int pk_intEmployeeId { get; set; }
        public int pk_intInsuranceId { get; set; }

        public int fk_intEmpBeneficiaryId { get; set; }
        public int fk_intSpBeneficiaryId { get; set; }
        public int? fk_intAgeBand { get; set; }
        public int? fk_InsuranceSlabId { get; set; }
        public int? fk_OfficeMasterId { get; set; }
        public string strAgeBand { get; set; }
        public string strOfficeName { get; set; }
        public string strOfficeCode { get; set; }
        public string strEmployeeCode { get; set; }
        public string strExEmployeeGrade { get; set; }
        public string strEmployeeName { get; set; }
        public string strSpouseName { get; set; }
        public string strBeneficiaryName { get; set; }
        public string strRelation { get; set; }
        public string strSex { get; set; }
        public DateTime? dtDOB { get; set; }
        public int? intAge { get; set; }
        public DateTime? dtAsOnDate { get; set; }
        public string strEmail { get; set; }
        public string strMobile { get; set; }
        public DateTime? dtRegistrationApprovedDate { get; set; }
        public string strExEmployeeOld_NewStatus { get; set; }
        public string strRemarks { get; set; }
        public string strHealthCardNo { get; set; }
        public bool? IsActive { get; set; }
        public bool? InsIsActive { get; set; }

        public DateTime? dtEntryDate { get; set; }
        public DateTime? dtUpdatedate { get; set; }
        //public string strEmployeeName { get; set; }
        //public string strSpouseName { get; set; }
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
        public string strNomineeName { get; set; }
        public string strFileUploadCancelledCheque { get; set; }
        public string strFileUploadECSMandate { get; set; }
        public bool? IsSeparated { get; set; }
        public int? intYearOfSeparation { get; set; }
        public int? intYearOfRetirement { get; set; }
        public bool? IsAdminApproved { get; set; }
        public bool? IsEmployeeExpired { get; set; }
        public bool? IsSpouseExpired { get; set; }
        public string strBIDRName { get; set; }
        public int fk_FinYearId { get; set; }
        public string strFinYear { get; set; }
        public string strPremiumStatus { get; set; }
        public DateTime? dtPaymentOptDate { get; set; }
        public int intBeneficiaryFullPremium { get; set; }
        public int intFebruaryPremium { get; set; }
        public int intMarchPremium { get; set; }
        public int intAprilPremium { get; set; }
        public int intMayPremium { get; set; }
        public int intJunePremium { get; set; }
        public int intJulyPremium { get; set; }
        public int intAugustPremium { get; set; }
        public int intSeptemberPremium { get; set; }
        public int intOctoberPremium { get; set; }
        public int intNovemberPremium { get; set; }
        public int intDecemberPremium { get; set; }
        public int intJanuaryPremium { get; set; }

        public DateTime? dtStartDate { get; set; }
        public DateTime? dtEndDate { get; set; }
        public DateTime? dtRetirementDate { get; set; }
        public string strFileUploadLifeCertificateBeneficiary { get; set; }
    }
}