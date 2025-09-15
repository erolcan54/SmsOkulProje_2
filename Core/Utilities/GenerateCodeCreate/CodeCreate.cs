using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Utilities.GenerateCodeCreate
{
    public static class CodeCreate
    {
        public static string SixCodeCreate() {
            string code=null;
            Random random = new Random();
                code = random.Next(100000,999999).ToString();
            
            return code;
        }
    }
}
