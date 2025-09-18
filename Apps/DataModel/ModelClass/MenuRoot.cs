using Newtonsoft.Json;
using System.Collections.Generic;

namespace IvaDiag.ModelClass
{
    public class MenuRoot
    {
        [JsonProperty("Menu")]
        public List<MenuItems> MenuDetail { get; set; }
    }
}
