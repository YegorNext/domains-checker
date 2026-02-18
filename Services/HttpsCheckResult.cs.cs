using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebApplication1.Services
{
    public class HttpsCheckResult
    {
        public string Domain { get; set; }
        public bool IsHttpsAvailable { get; set; }
        public int? StatusCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}
