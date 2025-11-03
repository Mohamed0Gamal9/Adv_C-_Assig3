using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adv_C__Assig3
{
    internal class BookFunctions
    {
        public static string GetTitle(Book B)
        {
            return B.title;
        }

        public static string GetAuthors(Book B)
        {
     
            return B.auther;
        }

        public static string GetPrice(Book B)
        {
            return B.price.ToString();
        }
    }
}
