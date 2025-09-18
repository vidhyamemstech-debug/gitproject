using Newtonsoft.Json;

namespace IvaDiag.DataModel.DtcModel
{
    public class DtcList
    {
        [JsonProperty("cSno")]
        public string CSno { get; set; }
        [JsonProperty("cCode")]
        public string CCode { get; set; }
        [JsonProperty("cText")]
        public string CText { get; set; }
        [JsonProperty("cDescription")]
        public string CDescription { get; set; }
    }
}
