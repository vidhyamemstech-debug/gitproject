using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EV_Diag
{
    public class Conversions
    {
        internal string GetStringConversion(string value)
        {
            var st = "";
            if (value == "DTC1")
            { st = "Active"; }
            else if (value == "DTC2")
            { st = "Active Current Cycle"; }
            else if (value == "DTC4")
            { st = "Pending"; }
            else if (value == "DTC8")
            { st = "Confirmed"; }
            return st;
        }
    }

}
