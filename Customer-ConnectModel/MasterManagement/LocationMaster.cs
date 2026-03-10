using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.MasterManagement
{
    public class LocationPincodeMaster
    {
        public Int64 id { get; set; }
        public string stateCode { get; set; }
        public string stateName { get; set; }
        public string cityName { get; set; }
        public string pinCode { get; set; }
        public string postalCode { get; set; }
        public string regionCode { get; set; }
        public string address1 { get; set; }
        public string address2 { get; set; }
    }

    public class LocationPincodeMasterFilter : AbstractGlobalFilter
    {
        public IEnumerable<LocationPincodeMaster> locationPincodeMaster { get; set; }
    }


    public class LocationMaster
    {
        public Int64 id { get; set; }
        public string stateCode { get; set; }
        public string stateName { get; set; }
        public string cityName { get; set; }
        public string regionCode { get; set; }
        public string region { get; set; }
        
    }

    public class LocationMasterFilter : AbstractGlobalFilter
    {
        public IEnumerable<LocationMaster> locationMaster { get; set; }
    }


    public class CityMaster
    {
        public string stateCode { get; set; }
        public string stateName { get; set; }
        public string cityName { get; set; }
    }

    public class StateMaster
    {
        public string stateCode { get; set; }
        public string stateName { get; set; }
    }
}
