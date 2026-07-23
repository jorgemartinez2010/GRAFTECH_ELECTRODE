using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GRAFTECH.Models.req
{
    public class PrintElectrodeReq
    {
        public string FO_Number { get; set; }
        public string BOS_Number { get; set; }
        public string Language { get; set; }
        public string Printer_Language { get; set; } = "ZPL";
    }
}