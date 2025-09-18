using Newtonsoft.Json;
using System.Collections.Generic;

namespace IvaDiag.DataModel.DtcModel
{
    public class DtcRoot
    {

        [JsonProperty("DtcEraseConfigDetails")]
        public List<DtcEraseConfigList> EraseConfigList { get; set; }
        [JsonProperty("DtcReadConfigDetails")]
        public List<DtcReadConfigList> ReadConfigList { get; set; }
    }
}
