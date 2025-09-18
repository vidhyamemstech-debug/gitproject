using Newtonsoft.Json;

namespace IvaDiag.DataModel
{
    public class DynamicParameterItem
    {
        [JsonProperty("cContent")]
        public string CContent { get; set; }
        [JsonProperty("cValue")]
        public string CValue { get; set; }
        [JsonProperty("cParentCategory")]
        public string CParentCategory { get; set; }
        [JsonProperty("cChildCategory")]
        public string CChildCategory { get; set; }
    }
}
