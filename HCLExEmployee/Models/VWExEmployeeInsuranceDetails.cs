using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HCLExEmployee.Models
{
    public class VWExEmployeeInsuranceDetails
    {
        [Key]
        public int pk_intEmployeeInsuranceId { get; set; }       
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
        public string strPremiumStatus { get; set; }
        public DateTime dtPaymentOptDate { get; set; }
        public int intPremiumAmountTotal { get; set; }
        public int intBeneficiaryFullPremiumEMP { get; set; }        
        public int intFebruaryPremiumEMP { get; set; }
        public int intMarchPremiumEMP { get; set; }
        public int intAprilPremiumEMP { get; set; }
        public int intMayPremiumEMP { get; set; }
        public int intJunePremiumEMP { get; set; }
        public int intJulyPremiumEMP { get; set; }
        public int intAugustPremiumEMP { get; set; }
        public int intSeptemberPremiumEMP { get; set; }
        public int intOctoberPremiumEMP { get; set; }
        public int intNovemberPremiumEMP { get; set; }
        public int intDecemberPremiumEMP { get; set; }
        public int intJanuaryPremiumEMP { get; set; }
        public int intPremiumAmountSpouse { get; set; }

        public int intBeneficiaryFullPremiumSP { get; set; }
        public int intFebruaryPremiumSP { get; set; }
        public int intMarchPremiumSP { get; set; }
        public int intAprilPremiumSP { get; set; }
        public int intMayPremiumSP { get; set; }
        public int intJunePremiumSP { get; set; }
        public int intJulyPremiumSP { get; set; }
        public int intAugustPremiumSP { get; set; }
        public int intSeptemberPremiumSP { get; set; }
        public int intOctoberPremiumSP { get; set; }
        public int intNovemberPremiumSP { get; set; }
        public int intDecemberPremiumSP { get; set; }
        public int intJanuaryPremiumSP { get; set; }
        //public int intTotalPremiumAmount { get; set; }
        public string strRemarks { get; set; }
        public bool? IsPaid { get; set; }
        public bool? IsAdminApproved { get; set; }
        public bool IsActive { get; set; }
        public DateTime? dtEntryDate { get; set; }
        public DateTime? dtUpdateDate { get; set; }
        public DateTime? dtAdminApprovedDate { get; set; }
        public string strEmployeeName { get; set; }
        public string strSpouseName { get; set; }
        public string strLastOffice { get; set; }        
        public string strLastDesignation { get; set; }
        //public string strMobile { get; set; }
        //public string strEmail { get; set; }
        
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
        public string strFileUploadECSMandate { get; set; }        
        public string strAccountHolderName { get; set; }       
        public string strAccountNumber { get; set; }       
        public string strBankName { get; set; }       
        public string strBankBranchAddresswithPIN { get; set; }       
        public string strIFSCCode { get; set; }       
        public string strFileUploadCancelledCheque { get; set; }       
        public bool? IsSeparated { get; set; }
        public int? intYearOfSeparation { get; set; }
        public int? intYearOfRetirement { get; set; }
        public bool? IsEmployeeExpired { get; set; }
        public bool? IsSpouseExpired { get; set; }
        public string strOfficeName { get; set; }
        public string strOfficeCode { get; set; }
        public string strBIDRNameEMP { get; set; }
        public string strFinYearEMP { get; set; }
        public string strAgeBandEMP { get; set; }
        public string strAgeBandSP { get; set; }
        public string strExEmployeeGradeEMP { get; set; }
        public string strRelationEMP { get; set; }
        public string strSexEMP { get; set; }
        public DateTime dtDOBEMP { get; set; }
        public int intAgeEMP { get; set; }
        public DateTime dtAsOnDateEMP { get; set; }
        public string strEmailEMP { get; set; }
        public string strMobileEMP { get; set; }
        public string strExEmployeeGradeSP { get; set; }
        public string strRelationSP { get; set; }
        public string strSexSP { get; set; }
        public DateTime dtDOBSP { get; set; }
        public int intAgeSP { get; set; }
        public DateTime dtAsOnDateSP { get; set; }
        public string strEmailSP { get; set; }
        public string strMobileSP { get; set; }
        public string strPaymentMode { get; set; }
        public string strTransactionNo { get; set; }
        public string strReferenceNo { get; set; }

        //tbl_transactions
        public int pk_intTransactionsId { get; set; }
        public string strTransactionsId { get; set; }
        public int fkintEmpProfileId { get; set; }
        public int? fkintEmpInsuranceId { get; set; }
        public int? fkintEmpBeneficiaryId { get; set; }
        public string strApplicationNo { get; set; }
        public string strEmpCode { get; set; }
        public decimal? decHCLAmount { get; set; }
        public decimal? decPayuAmount { get; set; }
        public string strMihPayId { get; set; }
        public string strMode { get; set; }
        public string strStatus { get; set; }
        public string strError { get; set; }
        public string strPgType { get; set; }
        public string strBankRefNum { get; set; }
        public string strUnmappedstatus { get; set; }
        public string strPayUMoneyId { get; set; }
        public DateTime? dtTransactionsDate { get; set; }
        public Nullable<decimal> EmployeeInsuranceAmount { get; set; }
        public Nullable<decimal> SpouseInsuranceAmount { get; set; }




    }
} 
      
      
      
       