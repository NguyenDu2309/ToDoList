using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;

namespace UseCases
{
    public interface IToDoItemRespository
    {
        void Add(ToDoItem item);
        void Delete(int id);
        ToDoItem? GetById(int id);
        IEnumerable<ToDoItem> GetItems();
        void Update(ToDoItem item);
    }
}
