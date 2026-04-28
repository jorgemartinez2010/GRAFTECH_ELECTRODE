using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GRAFTECH.Models.req
{
    public class PwdSupReq
    {
        public string PwdSup { get; set; }
        public string UpdPin { get; set; }
        public string BosNumber { get; set; }
        public string NippleID { get; set; }
        public int Lecture { get; set; }
        public int Torque { get; set; }

        // de guardar
        public int Order_ID { get; set; }
        public string SizeCode { get; set; }
        public int Package { get; set; }
        public string Precet { get; set; }

        // de editar
        public int Order_Detail_ID { get; set; }
        public string FO_Number { get; set; }
        public int PalletNumber { get; set; }
        public int TruckNumber { get; set; }
    }
}