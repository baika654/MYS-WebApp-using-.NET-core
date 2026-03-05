using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyMVCApplication.Models
{
    public class Login
    {
        public string EmailId { get; set; }
        public string PassWordString { get; set; }
        public int Age { get; set; }

        public string LoginState { get; set; }

        
    }
}
