using Newtonsoft.Json;

namespace IvaDiag.DataModel.DtcModel
{
    public class DtcReadConfigList
    {
        [JsonProperty("cSno")]
        public string CSno { get; set; }
        [JsonProperty("cServiceList")]
        public string CServiceList { get; set; }
        [JsonProperty("cRoutine")]
        public string CRoutine { get; set; }
        [JsonProperty("cRoutineParam")]
        public string CRoutineParam { get; set; }
    }
}
