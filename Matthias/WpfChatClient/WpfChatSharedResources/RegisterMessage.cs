using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfChatSharedResources
{
    [Serializable]
    public class RegisterMessage
    {
        public string name { get; set; }
        public string password { get; set; }
        public bool success { get; set; } = false;
        public string errorMessage { get; set; } = string.Empty;
    }
}
