using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GRAFTECH.Models.req
{
    public class PrintPalletReq
    {
        public int Order_ID { get; set; }
        public int Pallet_Number { get; set; }
        public string Language { get; set; }
        public string Printer_Language { get; set; } = "ZPL";
    }
}