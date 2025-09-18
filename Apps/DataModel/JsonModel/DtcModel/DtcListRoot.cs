using Newtonsoft.Json;
using System.Collections.Generic;

namespace IvaDiag.DataModel.DtcModel
{
    public class DtcListRoot
    {
        [JsonProperty("DtcDetails")]
        public List<DtcList> DtcListDetail { get; set; }
    }
}
