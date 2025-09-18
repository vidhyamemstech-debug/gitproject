using Newtonsoft.Json;

namespace IvaDiag.DataModel
{
    public class VehicleListModelClass
    {
        [JsonProperty("cOemname")]
        public string COemName { get; set; }

        [JsonProperty("cBase")]
        public string CBase { get; set; }

        [JsonProperty("cECUList")]
        public string CECUList { get; set; }

        [JsonProperty("cModelYear")]
        public string CModelYear { get; set; }


        [JsonProperty("cModelName")]
        public string CModelName { get; set; }

        [JsonProperty("cType")]
        public string CType { get; set; }

        [JsonProperty("cVariantName")]
        public string CVariantName { get; set; }

        //public string cBase { get; set; }
        //public string cECUList { get; set; }
        //public string cModelYear { get; set; }
        //public string cModelName { get; set; }
        //public string cType { get; set; }
        //public string cVariantName { get; set; }

    }
}
