using Newtonsoft.Json;

namespace IvaDiag.ModelClass
{
    public class DyParamter
    {
        [JsonProperty("cContent")]
        public string CContent { get; set; }
        [JsonProperty("cValue")]
        public string CValue { get; set; }
    }
}
