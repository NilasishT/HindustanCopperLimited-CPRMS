using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace HCLExEmployee.Models
{
    public class tbl_mstInsuranceSlab
    {
        [Key]
        public int pk_intInsuranceId { get; set; }
        [Required(ErrorMessage = "Financial Year is Required")]
        public int fk_FinYearId { get; set; }
        [Required(ErrorMessage = "BIDR is Required")]
        public int fk_intBIDRId { get; set; }
        [Required(ErrorMessage = "Age Band is Required")]
        public int fk_AgeBandId { get; set; }
        [Required(ErrorMessage = "Premium Amount is Required")]
        public int intTotalPremiumAmount { get; set; }
        
        [Required(ErrorMessage = "Premium Amount is Required")]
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
        public Boolean? IsActive { get; set; }
        [Required(ErrorMessage = "Start date is Required")]
        public DateTime? dtStartDate { get; set; }
        [Required(ErrorMessage = "End date is Required")]
        public DateTime? dtEndDate { get; set; }
            
        public DateTime? dtEntryDate { get; set; }
        public DateTime? dtUpdateDate { get; set; }
    }
}