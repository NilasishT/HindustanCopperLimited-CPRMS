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
    public class VW_InsuranceBIDRAgeBand
    {
        [Key]
        public int pk_intInsuranceId { get; set; }        
        public int fk_FinYearId { get; set; }   
        public int fk_intBIDRId { get; set; }        
        public int fk_AgeBandId { get; set; }
        public int intTotalPremiumAmount { get; set; }        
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
        public string strBIDRName { get; set; }      
        public string strFinYear { get; set; }        
        public string strAgeBand { get; set; }        
        public bool IsActive { get; set; }
        public DateTime? dtEntryDate { get; set; }
        public DateTime? dtUpdateDate { get; set; }
        public DateTime? dtLastDateofSubmission { get; set; }        
        public DateTime? dtStartDate { get; set; }
        public DateTime? dtEndDate { get; set; }             

    }
}

