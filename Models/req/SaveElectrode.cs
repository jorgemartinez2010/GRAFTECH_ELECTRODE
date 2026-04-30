using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GRAFTECH.Models.req
{
    public class SaveElectrode
    {
        public string PinId { get; set; }
        public int Order_ID { get; set; }
        public string BosNumber { get; set; }
        public string SizeCode { get; set; }
        public int Package { get; set; }
        public string PinNumber { get; set; }
        public decimal Lecture { get; set; }
        public decimal Torque { get; set; }
        public string NippleID { get; set; }
        public string PinPNOrd { get; set; }
        public string Precet { get; set; }
        public bool isSupervisorAuthenticated { get; set; }
    }
}
//