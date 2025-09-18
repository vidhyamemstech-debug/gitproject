using Newtonsoft.Json;
using System.Collections.Generic;

namespace IvaDiag.ModelClass
{
    [JsonObject("GetOemListResult")]
    public class OemRootClass
    {

        [JsonProperty("History")]
        public List<OemHistory> Oem_History { get; set; }
        [JsonProperty("OEMList")]
        public List<OemList> Oem_List { get; set; }
        [JsonProperty("SupportedHardware")]
        public List<OemSupprtHardware> Oem_sHardware { get; set; }
    }
}
