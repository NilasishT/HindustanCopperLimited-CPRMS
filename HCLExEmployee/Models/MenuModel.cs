using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HCLExEmployee.Models
{
    public class MenuModel
    {

        public int pk_intMenuId { get; set; }
        public string strMenuText { get; set; }
        public string strMenuUrl { get; set; }
        public Nullable<bool> bitIsAdmin { get; set; }
        public int intMenuParentId { get; set; }
        public Nullable<int> intOrderId { get; set; }
        public Nullable<bool> bitIsVisible { get; set; }
        public string strMenuClass { get; set; }
        public string strUserType { get; set; }
        public string strLIClass { get; set; }
        public string strIconClass { get; set; }
        public string strSpan1Class { get; set; }
        public string strSpan2Class { get; set; }
        public string strSubULClass { get; set; }
        public string strSubLIClass { get; set; }
        public string strSpanMenuCount { get; set; }
        public string strMenuFullpath { get; set; }
        public int bitViewRight { get; set; }
        public int? bitCreateRight { get; set; }
        public int? bitEditRight { get; set; }
        public int? bitDeleteRight { get; set; }
        public int? bitApprovalRight { get; set; }



    }
}