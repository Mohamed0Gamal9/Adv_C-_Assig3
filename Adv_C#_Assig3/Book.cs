using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adv_C__Assig3
{
    internal class Book
    {

        public string isbn { get; set; }
        public string title { get; set; }
      
        public string auther { get; set; } 
        public DateTime PublicationDate { get; set; }
        public double price { get; set; }

        public Book(string isbn, string title, string auther, DateTime publicationDate, double price)
        {
            this.isbn = isbn;
            this.title = title;
            this.auther = auther;
            PublicationDate = publicationDate;
            this.price = price;
        } 


        public override string ToString()
        {
            return $"{title} by {auther} on {PublicationDate},price{price}";
        }
    }
}
