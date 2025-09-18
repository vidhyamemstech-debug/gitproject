using Newtonsoft.Json;

namespace IvaDiag.DataModel.OemRoot
{
    public class OemList
    {
        [JsonProperty("DisplayText")]
        public string CManufacturar { get; set; }

        [JsonProperty("vehicleList")]
        public string CVehicleList { get; set; }
    }
}