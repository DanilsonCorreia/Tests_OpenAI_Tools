using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestsTools.Models
{
    public class McpRequest
    {
        public string Tool { get; set; } = string.Empty;
        public Dictionary<string, object> Params { get; set; } = new();
    }
}
