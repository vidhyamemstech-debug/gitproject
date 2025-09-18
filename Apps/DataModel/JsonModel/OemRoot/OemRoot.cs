using Newtonsoft.Json;
using System.Collections.Generic;

namespace IvaDiag.DataModel.OemRoot
{
    public class OemRoot
    {
        [JsonProperty("History")]
        public List<OemHistory> Oem_History { get; set; }
        [JsonProperty("OEMList")]
        public List<OemList> Oem_List { get; set; }
        [JsonProperty("SupportedHardware")]
        public List<OemSuppotHardware> Oem_sHardware { get; set; }
    }
}