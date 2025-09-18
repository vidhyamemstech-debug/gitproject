
using Newtonsoft.Json;

namespace IvaDiag.ModelClass
{
    public class MenuItems
    {
        [JsonProperty("cMenuName")]
        public string CmenuName { get; set; }

        [JsonProperty("cId")]
        public string CmenuID { get; set; }
    }
}
