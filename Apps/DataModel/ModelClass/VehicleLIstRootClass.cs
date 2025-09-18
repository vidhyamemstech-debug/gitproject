using Newtonsoft.Json;
using System.Collections.Generic;

namespace IvaDiag.DataModel
{
    public class VehicleLIstRootClass
    {
        [JsonProperty("VehicleDetail")]
        public List<VehicleListModelClass> VehicleDetail { get; set; }
    }
}
