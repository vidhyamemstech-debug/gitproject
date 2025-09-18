using Newtonsoft.Json;

namespace IvaDiag.DataModel.GroupModel
{
    public class GroupList
    {
        [JsonProperty("cItemType")]
        public string CItemType { get; set; }
        [JsonProperty("cParentName")]
        public string CParentName { get; set; }
        [JsonProperty("cChildName")]
        public string CChildName { get; set; }
        [JsonProperty("cItemname ")]
        public string CItemname { get; set; }
    }

    public class GroupRoot
    {
        [JsonProperty("Groups")]
        public GroupList[] GroupListDatas;
    }
}