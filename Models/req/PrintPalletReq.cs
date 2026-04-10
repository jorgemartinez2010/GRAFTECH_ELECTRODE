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
        public string ORDER_PALLET_LANG { get; set; }
    }
}