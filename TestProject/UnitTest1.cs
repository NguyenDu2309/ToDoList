using System.Collections.Generic;
using System.Linq;
using UseCases;
using Entities;
using Xunit;

namespace TestProject
{
    public class UnitTest1
    {
        // Simple in-memory repository for testing
        private class InMemoryToDoItemRepository : IToDoItemRespository
        {
            private readonly List<ToDoItem> _items = new();

            public void Add(ToDoItem item)
            {
                if (item.Id == 0)
                    item.Id = _items.Count > 0 ? _items.Max(i => i.Id) + 1 : 1;
                _items.Add(item);
            }

            public void Delete(int id)
            {
                var item = _items.FirstOrDefault(i => i.Id == id);
                if (item != null)
                    _items.Remove(item);
            }

            public ToDoItem? GetById(int id) => _items.FirstOrDefault(i => i.Id == id);

            public IEnumerable<ToDoItem> GetItems() => _items.ToList();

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

        [Fact]
        public void Add_ShouldAddItem()
        {
            var repo = new InMemoryToDoItemRepository();
            var manager = new TodoListManager(repo);
            var item = new ToDoItem { Text = "Test" };

            manager.Add(item);

            var items = manager.getItems().ToList();
            Assert.Single(items);
            Assert.Equal("Test", items[0].Text);
            Assert.False(items[0].IsComplete);
        }

        [Fact]
        public void Delete_ShouldRemoveItem()
        {
            var repo = new InMemoryToDoItemRepository();
            var manager = new TodoListManager(repo);
            var item = new ToDoItem { Text = "Test" };
            manager.Add(item);
            var id = manager.getItems().First().Id;

            manager.Delete(id);

            Assert.Empty(manager.getItems());
        }

        [Fact]
        public void MarkComplete_ShouldSetIsCompleteTrue()
        {
            var repo = new InMemoryToDoItemRepository();
            var manager = new TodoListManager(repo);
            var item = new ToDoItem { Text = "Test" };
            manager.Add(item);
            var id = manager.getItems().First().Id;

            manager.MarkComplete(id);

            var updated = manager.getItems().First();
            Assert.True(updated.IsComplete);
        }

        [Fact]
        public void getItems_ShouldReturnAllItems()
        {
            var repo = new InMemoryToDoItemRepository();
            var manager = new TodoListManager(repo);
            manager.Add(new ToDoItem { Text = "A" });
            manager.Add(new ToDoItem { Text = "B" });

            var items = manager.getItems().ToList();

            Assert.Equal(2, items.Count);
            Assert.Contains(items, i => i.Text == "A");
            Assert.Contains(items, i => i.Text == "B");
        }
    }
}