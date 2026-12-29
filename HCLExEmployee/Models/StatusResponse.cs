using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HCLExEmployee.Models
{
    public class StatusResponse
    {
        public long Id { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string ExMessage { get; set; }
    }
}