using Newtonsoft.Json;
using System;

namespace LG_CustomerModel.AbstractModel
{
    class AbstractManagement
    {
    } 

    
    public abstract class AbstractGlobalUser
    {
        
        public abstract string userId { get; set; }
        
        public abstract string userRole { get; set; }
    }


    [JsonObject(MemberSerialization.OptIn)]
    public abstract class AbstractGlobalChannel
    {
        [JsonProperty]
        public abstract string userId { get; set; }
        [JsonProperty]
        public abstract string branch { get; set; }
        [JsonProperty]
        public abstract string designation { get; set; }
    }


    
    public abstract class AbstractGlobalFilter
    {
        
        public Int64 draw { get; set; }
        
        public Int64 start { get; set; }
        
        public  int length { get; set; }

        public Int64 totalRowCount { get; set; }
        
        public  string sortColumn { get; set; }
        
        public  string sortDirection { get; set; }
        
        public  string filterText { get; set; }

        public string filterBy { get; set; }

        public string searchText { get; set; }

        public  DateTime? dateFrom { get; set; }
        
        public  DateTime? dateTo { get; set; }
        
        public  string dateFormat { get; set; }
        

    }


}
