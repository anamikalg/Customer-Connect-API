using LG_CustomerModel.AbstractModel;
using LG_CustomerModel.CommonModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.ContactUs
{
    public class ContactUs_Email : AbstractGlobalUser
    {
        public string Name { get; set; }
        public string Contact_Number { get; set; }
        public string Product_Category {  get; set; }
        public string LG_REF_Number {  get; set; }
        public string Issue_Description {  get; set; }
        public List<FileUpload> fileUpload {  get; set; }
        public override string userId { get; set; }
        public override string userRole { get; set; }
    }
}
