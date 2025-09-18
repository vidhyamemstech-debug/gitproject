using Newtonsoft.Json;

namespace IvaDiag.DataModel.ReadInfoModel
{
    public class Info
    {
        [JsonProperty("cVechicleName")]
        public string CVechicleName { get; set; }
        [JsonProperty("cImage")]
        public string CImage { get; set; }
        [JsonProperty("cRegistraionNo")]
        public string CRegistrationNo { get; set; }


        [JsonProperty("cVinData")]
        public string CVinData { get; set; }
        [JsonProperty("cProgrammingDate")]
        public string CProgrammingDate { get; set; }
        [JsonProperty("cSoftwareID")]
        public string CSoftwareID { get; set; }
    }
}
