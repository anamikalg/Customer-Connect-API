using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.MasterManagement
{
    public class BannerImageResponseViewModel
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        
        [JsonProperty("image_Path")]
        public string Image_Path { get; set; }

        [JsonProperty("isActive")]
        public bool IsActive { get; set; }

        [JsonProperty("isDeleted")]
        public bool IsDeleted { get; set; }
    }
}
