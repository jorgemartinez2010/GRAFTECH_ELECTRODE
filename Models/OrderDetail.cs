using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GRAFTECH.Models
{
    public class OrderDetail
    {
        public int Order_ID { get; set; }
        public string Measure { get; set; }
        public string Socket { get; set; }
        public string MeasurementSystemCode { get; set; }
        public int PiecesPerTruck { get; set; }
        public int PiecesPerPallet { get; set; }
        public string Language_Code { get; set; }
        public int Package_Dunnage_ID { get; set; }
        public byte Ship_Flag { get; set; }
        public string PIN_PN_1_MONTERREY { get; set; }
        public string Precet { get; set; }
    }
}