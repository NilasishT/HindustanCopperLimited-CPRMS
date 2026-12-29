using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace HCLExEmployee.Models
{
    public class tbl_PaymentButtonFeatures
    {
        [Key]
      public int pk_intpaymenyButtonFeatureId { get; set; }
        public bool IsEnabledPaymentButton { get; set; }
        public DateTime? dtEntrydate { get; set; }
        public DateTime? dtUpdatedate { get; set; }
    }
}