using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GRAFTECH.Models
{
    public class ElectrodeDetail
    {
        public int Order_Detail_Id { get; set; }
        public string FO_Number { get; set; }
        public string BOS_Number { get; set; }
        public string Mch_Pin_Number { get; set; }
        public float Mch_Pin_Precet_Reading { get; set; }
        public float Mch_Torque_Value { get; set; }
        public int Pallet_Number { get; set; }
        public int Truck_Number { get; set; }
        public string Language_Code { get; set; }
        public string Stencil_Id { get; set; }
        public string First_Piece_In_Pallet { get; set; }
        public string ORDER_PALLET_LANG { get; set; }
        public string Precet { get; set; }
        public string ElectPrint { get; set; }
    }
}