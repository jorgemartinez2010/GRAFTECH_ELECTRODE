using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GRAFTECH.Models.res
{
    public class PrintLabelResponse
    {
        public string LabelCode { get; set; } = string.Empty;
        public string PrinterIpAddress { get; set; } = string.Empty;
        public string PrinterPort { get; set; } = string.Empty;
    }
}