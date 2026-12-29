using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace HCLExEmployee.Models
{
    public class VWExEmployeeProfileDetails
    {
        [Key]
        public int pk_intEmployeeId { get; set; }
        public int fk_intEmpBeneficiaryId { get; set; }
        public int fk_intSpBeneficiaryId { get; set; }
        public int fk_intOfficeMasterId { get; set; }
        public string strEmployeeName { get; set; }
        public string strSpouseName { get; set; }
        public string strEmployeeCode { get; set; }
        public string strLastOffice { get; set; }
        public string strLastDesignation { get; set; }
        public string strPremiumStatus { get; set; }
        public DateTime? dtPaymentOptDate { get; set; }
        public string strFileUploadservicecertificate { get; set; }
        public string strFileUploadLifeCertificate { get; set; }
        public string strFileUploadDeathCertificateofEmployee { get; set; }
        public string strFileUploadDeathCertificateofSpouse { get; set; }
        public bool? IsEmployeeExpired { get; set; }
        public bool? IsSpouseExpired { get; set; }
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
        public int? intYearOfSeparation { get; set; }
        public int? intYearOfRetirement { get; set; }
        public string strHealthCardNo { get; set; }
        public string strRemarks { get; set; }
        public bool? IsAdminApproved { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? dtEntryDate { get; set; }
        public DateTime? dtUpdateDate { get; set; }
        public string strOfficeName { get; set; }
        public string strOfficeCode { get; set; }
        public string strBIDRNameEMP { get; set; }
        public string strBIDRNameSP { get; set; }
        public string strFinYearEMP { get; set; }
        public string strFinYearSP { get; set; }
        public int? fk_FinYearIdEMP { get; set; }
        public int? fk_FinYearIdSP { get; set; }
        public int? fk_intBIDRIdEMP { get; set; }
        public int? fk_intBIDRIdSP { get; set; }
        //public int intPremiumAmountEMP { get; set; }
        public int? intTotalPremiumAmountEMP { get; set; }
        //public int? intPremiumAmountEmp { get; set; }
        public int? intBeneficiaryFullPremiumEMP { get; set; }
        public string strFileUploadLifeCertificateBeneficiary { get; set; }
        
        public int? intFebruaryPremiumEMP { get; set; }
        public int? intMarchPremiumEMP { get; set; }
        public int? intAprilPremiumEMP { get; set; }
        public int? intMayPremiumEMP { get; set; }
        public int? intJunePremiumEMP { get; set; }
        public int? intJulyPremiumEMP { get; set; }
        public int? intAugustPremiumEMP { get; set; }
        public int? intSeptemberPremiumEMP { get; set; }
        public int? intOctoberPremiumEMP { get; set; }
        public int? intNovemberPremiumEMP { get; set; }
        public int? intDecemberPremiumEMP { get; set; }
        public int? intJanuaryPremiumEMP { get; set; }


        public string strVerify { get; set; }
        public string strAgeBandEMP { get; set; }
        public string strAgeBandSP { get; set; }
        public string strExEmployeeGradeEMP { get; set; }
        public DateTime? dtRegistrationApprovedDate { get; set; }
        public string strRelationEMP { get; set; }
        public string strSexEMP { get; set; }
        public DateTime? dtDOBEMP { get; set; }
        public int? intAgeEMP { get; set; }
        public DateTime? dtAsOnDateEMP { get; set; }
        public string strEmailEMP { get; set; }
        public string strMobileEMP { get; set; }
        public string strExEmployeeGradeSP { get; set; }
        public string strRelationSP { get; set; }
        public string strSexSP { get; set; }
        public DateTime? dtDOBSP { get; set; }
        public int? intAgeSP { get; set; }
        public DateTime? dtAsOnDateSP { get; set; }
        public string strEmailSP { get; set; }
        public string strMobileSP { get; set; }
        //public int intPremiumAmountSP { get; set; }
        public int? intTotalPremiumAmountSP { get; set; }
        //public int? intPremiumAmountSpouse { get; set; }
        public int? intBeneficiaryFullPremiumSP { get; set; }
        
        public int? intFebruaryPremiumSP { get; set; }
        public int? intMarchPremiumSP { get; set; }
        public int? intAprilPremiumSP { get; set; }
        public int? intMayPremiumSP { get; set; }
        public int? intJunePremiumSP { get; set; }
        public int? intJulyPremiumSP { get; set; }
        public int? intAugustPremiumSP { get; set; }
        public int? intSeptemberPremiumSP { get; set; }
        public int? intOctoberPremiumSP { get; set; }
        public int? intNovemberPremiumSP { get; set; }
        public int? intDecemberPremiumSP { get; set; }
        public int? intJanuaryPremiumSP { get; set; }
        public int? fk_AgeBandIdSP { get; set; }
        public DateTime? dtRetirementDateSP { get; set; }

    }
}
