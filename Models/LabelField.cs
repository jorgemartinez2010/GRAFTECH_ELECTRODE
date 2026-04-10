using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GRAFTECH.Models
{
    public class LabelField
    {
        public string Placeholder { get; set; }
        public string Value { get; set; }

        public LabelField(string placeholder, string value)
        {
            Placeholder = placeholder;
            Value = value ?? string.Empty;
        }
    }
}