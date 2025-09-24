using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.BookClasses
{
    public partial class clsBook
    {
        public void SetTitle(string text) 
        {
            Title = text;
        }
        public string GetTitle() 
        {
            return Title;
        }

        public void SetAuthor(string text) 
        {
            Author = text;
        }
        public string GetAuthor() 
        {
            return Author;
        }
        public void SetPrice(float amount) 
        {
            Price = amount;
        }
        public float GetPrice() 
        {
            return Price;
        }

        public string GetInfo() 
        {
            return $"Title: {Title}\n Author: {Author}\n Price: {Price}";
        }
    }
}
