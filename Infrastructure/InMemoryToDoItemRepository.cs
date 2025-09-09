using System.Collections.Generic;
using System.Linq;
using UseCases;
using Entities;

namespace Infrastructure
{
    public class InMemoryToDoItemRepository : IToDoItemRespository
    {
        private readonly List<ToDoItem> _items;

        public InMemoryToDoItemRepository()
        {
            _items = [];
        }

        public void Add(ToDoItem item)
        { 
            _items.Add(item);
        }

        public void Delete(int id)
        {
            var item = _items.FirstOrDefault(i => i.Id == id);
            if (item != null)
            {
                _items.Remove(item);
            }
        }

        public ToDoItem? GetById(int id)
        {
            return _items.FirstOrDefault(i => i.Id == id);
        }

        public IEnumerable<ToDoItem> GetItems()
        {
            return _items.ToList();
        }

        public void Update(ToDoItem item)
        {
            var existing = _items.FirstOrDefault(i => i.Id == item.Id);
            if (existing != null)
            {
                existing.Text = item.Text;
                existing.IsComplete = item.IsComplete;
            }
        }
    }
}