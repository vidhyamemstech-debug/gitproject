using Newtonsoft.Json;

namespace IvaDiag.ModelClass
{
    public class OemHistory
    {
        [JsonProperty("Version")]
        public string CVersion { get; set; }
        [JsonProperty("Date")]
        public string CDate { get; set; }
        [JsonProperty("Author")]
        public string CAuthor { get; set; }
        [JsonProperty("Comments")]
        public string CComments { get; set; }
    }
}
