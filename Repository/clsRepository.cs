using BookStore.BookClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.Repository
{
    public delegate void Notify(clsBook v);

    public class clsRepository<T> 
    {
        public event Notify onAddedBook;

        private List<T> items = new List<T>();

        public void AddItem(T item) 
        {
            items.Add(item);
            AddedBook((clsBook)(object)item);
        }
       
        public void RemoveItem(T item) 
        {
            items.Remove(item);
        }

        public List<T> GetAll()
        {
            return items;
        }
        public void AddItems(List<T> items) 
        {
            this.items.AddRange(items);
        }


        public void AddedBook(clsBook v)
        {
            if (onAddedBook != null)
            {
                // call the event
                onAddedBook(v);
            }
        }

        

    }
}
