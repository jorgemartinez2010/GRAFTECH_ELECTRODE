using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GRAFTECH.Models
{
    public class ElectrodeLabel
    {
        public string CodeQR { get; set; }
        public string ELECTRODE_SIZE_MM { get; set; }
        public string ELECTRODE_SIZE_INCHES { get; set; }
        public string BOS_NUMBER { get; set; }
        public string IECNumber { get; set; }
        public double ELECTRODE_LENGTH_MM { get; set; }
        public double ELECTRODE_LENGTH_INCHES { get; set; }
        public double ELECTRODE_WEIGHT_KG { get; set; }
        public double ELECTRODE_WEIGHT_POUNDS { get; set; }
        public double PIN_WEIGHT_KG { get; set; }
        public double PIN_WEIGHT_POUNDS { get; set; }
        public double NET_WEIGHT_KG { get; set; }
        public double NET_WEIGHT_POUNDS { get; set; }
        public string CodeBr { get; set; }
    }
}