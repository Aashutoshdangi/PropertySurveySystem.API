using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PrpoertysAPI.Models
{
    public class APIResponse
    {
        public string Successcode { get; set; }
        public string Msg { get; set; }
        public object Data { get; set; }
        public object AdditionalData { get; set; }
    }
}