using Newtonsoft.Json;
using System.Collections.Generic;

namespace IvaDiag.DataModel.ReadInfoModel
{
    public class ReadInfoRoot
    {
        [JsonProperty("ReadInfo")]
        public List<Info> InfoList { get; set; }
    }
}
