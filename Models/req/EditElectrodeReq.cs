using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GRAFTECH.Models.req
{
    public class EditElectrodeReq
    {
        public int Order_ID { get; set; }
        public int Order_Detail_ID { get; set; }
        public string NippleID { get; set; }
        public string BosNumber { get; set; }
        public int Torque { get; set; }
        public int Lecture { get; set; }
        public string FO_Number { get; set; }
        public int PalletNumber { get; set; }
        public int TruckNumber { get; set; }
        public string PinPNOrd { get; set; }
        public bool isSupervisorAuthenticated { get; set; }
    }
}