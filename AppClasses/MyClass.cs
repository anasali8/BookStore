using BookStore.BookClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.AppClasses
{
    public static class MyClass
    {
        public static clsBook GetMostExpensiveBook(this List<clsBook> books)
        {
            int vIndex = 0;
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].GetPrice() > books[vIndex].GetPrice())
                {
                    vIndex = i;
                }
            }
            return books[vIndex];
        }
    }

}
