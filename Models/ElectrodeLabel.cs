using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GRAFTECH.Models
{
    public class ElectrodeLabel
    {
        public string LabelCode { get; set; } = string.Empty;
        public string PrinterIpAddress { get; set; } = string.Empty;
        public string PrinterPort { get; set; } = string.Empty;
    }
}