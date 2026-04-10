using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GRAFTECH.Models
{
    public class PalletLabel
    {
        public int PALLET_NUMBER { get; set; }
        public string ORDER_NUMBER { get; set; }
        public string Long_Name { get; set; }
        public string ADDRESS_1 { get; set; }
        public string ADDRESS_2 { get; set; }
        public string ADDRESS_3 { get; set; }
        public string ADDRESS_4 { get; set; }
        public string SHIP_DATE { get; set; }
        public string CUSTOMER_ORDER_NUMBER { get; set; }
        public int STENCIL_SEQUENCE { get; set; }
        public string STENCIL_SEQUENCE_LABEL { get; set; }
        public double NET_WEIGHT { get; set; }
        public double NET_WEIGHT_LB { get; set; }
        public double GROSS_WEIGHT { get; set; }
        public double GROSS_WEIGHT_LB { get; set; }
        public int PALLET_COUNT { get; set; }
        public int PIECES_PER_PALLET { get; set; }
        public int PIECE_COUNT { get; set; }
        public string COMPANY_NAME { get; set; }
        public string COMPANY_ADDRESS { get; set; }
        public string ORDER_TYPE { get; set; }
        public string GRADE { get; set; }
        public int DIAMETER_MM { get; set; }
        public int LENGTH_MM { get; set; }
        public string ADDITIONAL_INFO { get; set; }
        public string PART_NUMBER { get; set; }
        public string Grade2 { get; set; }
    }
}