using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cynapse
{
    internal class DateCls
    {
        public static string GetSystemDate()
        {
            return DateTime.Now.ToString("dd MMMM yyyy");
        }
    }
}
