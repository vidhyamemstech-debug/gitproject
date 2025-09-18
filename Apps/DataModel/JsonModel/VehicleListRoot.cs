using Newtonsoft.Json;
using System.Collections.Generic;

namespace IvaDiag.DataModel
{
    class VehicleListRoot
    {
        [JsonProperty("vehicleDetail")]
        public List<VehicleListModel> VehicleDetail { get; set; }
    }
}
