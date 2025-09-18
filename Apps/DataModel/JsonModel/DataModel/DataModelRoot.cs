using Newtonsoft.Json;
using System.Collections.Generic;

namespace IvaDiag.DataModel
{
    public class DataModelRoot
    {
        [JsonProperty("DynamicParameterList")]
        public List<DynamicParameterItem> DataList { get; set; }
    }
}
