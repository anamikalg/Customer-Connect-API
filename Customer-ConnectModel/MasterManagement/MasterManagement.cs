using System;
using Newtonsoft.Json;

namespace LG_CustomerModel.MasterManagement
{
    /// <summary>
    /// Class to Maintain all Masters
    /// </summary>
    class MasterManagement
    {
    }

    /// <summary>
    /// Branch Master
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class BranchMaster
    {
        [JsonProperty]
        public Int32 BranchId { get; set; }

        [JsonProperty]
        public string BranchName { get; set; }
    }

    /// <summary>
    /// Region Master
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class RegionMaster
    {
        [JsonProperty]
        public Int32 RegionId { get; set; }

        [JsonProperty]
        public string RegionName { get; set; }
    }

    /// <summary>
    /// Zone Master
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class ZoneMaster
    {
        [JsonProperty]
        public Int32 ZoneId { get; set; }

        [JsonProperty]
        public string ZoneName { get; set; }
    }

    /// <summary>
    /// class to hold respective resource
    /// which are align with him/her
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class ResourceManagement
    {
        [JsonProperty]
        public Int32? ResourceId { get; set; } = 0;

        [JsonProperty]
        public string ResourceName { get; set; }
    }

   

   

    [JsonObject(MemberSerialization.OptIn)]
    public class OutletMaster
    {
        [JsonProperty]
        public Int32? OutletId { get; set; }

        [JsonProperty]
        public string OutletName { get; set; }

        [JsonProperty]
        public string GTMCode { get; set; }
    }

    [JsonObject(MemberSerialization.OptIn)]
    public class ServiceTypeMaster
    {
        [JsonProperty]
        public Int32 id { get; set; }

        [JsonProperty]
        public string serviceType { get; set; }

        [JsonProperty]
        public bool isActive { get; set; }
    }

    [JsonObject(MemberSerialization.OptIn)]
    public class WarrantyStatusMaster
    {
        [JsonProperty]
        public Int32 id { get; set; }

        [JsonProperty]
        public string warrantyStatus { get; set; }

        [JsonProperty]
        public bool isActive { get; set; }
    }

    [JsonObject(MemberSerialization.OptIn)]
    public class WarrantyExtensionMaster
    {
        [JsonProperty]
        public Int32 id { get; set; }

        [JsonProperty]
        public string WarrantyExtension { get; set; }

        [JsonProperty]
        public string amcType { get; set; }

        [JsonProperty]
        public bool isActive { get; set; }
    }
}
