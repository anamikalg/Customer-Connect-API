using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.CommonModel
{
    public class FileUpload
    {
        public string fileName { get; set; }
        public string fileBase64 { get; set; }
        public string fileExtension { get; set; }
        public string filePath { get; set; }
    }
}
