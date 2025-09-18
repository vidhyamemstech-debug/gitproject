using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp.JsonModel.DtcModel
{
    class DtcList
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
