using Entities;

namespace UseCases
{
    public class TodoListManager
    {
        private readonly IToDoItemRespository respository;

        public TodoListManager(IToDoItemRespository resppository)
        {
            this.respository = resppository;
        }

        public IEnumerable<ToDoItem> getItems()
        {
            return respository.GetItems();
        }

        public void Add(ToDoItem item)
        {
            respository.Add(item);
        }

        public void MarkComplete(int id)
        {
            var item = respository.GetById(id);
            if (item != null)
            {
                item.IsComplete = true;
                respository.Update(item);
            }
        }
        public void Delete(int id)
        {
            respository.Delete(id);
        }
    }
}
