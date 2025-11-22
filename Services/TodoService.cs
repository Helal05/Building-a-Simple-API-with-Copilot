using TodoApiProject.Models;

namespace TodoApiProject.Services
{
    /// <summary>
    /// An in-memory implementation of the ITodoService for simple data storage.
    /// This is used for demonstration purposes.
    /// </summary>
    public class TodoService : ITodoService
    {
        // Static list to hold items in memory (data persists while the server is running).
        private static List<TodoItem> _todoItems = new List<TodoItem>
        {
            // Initial dummy data
            new TodoItem { Id = 1, Name = "Study Coursera .NET course", IsComplete = false },
            new TodoItem { Id = 2, Name = "Build the final API project", IsComplete = true }
        };
        
        // Counter for assigning unique IDs to new items.
        private static long _nextId = 3; 

        /// <inheritdoc/>
        public List<TodoItem> GetAll()
        {
            return _todoItems;
        }

        /// <inheritdoc/>
        public TodoItem? GetById(long id)
        {
            return _todoItems.FirstOrDefault(t => t.Id == id);
        }

        /// <inheritdoc/>
        public TodoItem Add(TodoItem item)
        {
            // Assign a unique ID before adding.
            item.Id = _nextId++;
            _todoItems.Add(item);
            return item;
        }

        /// <inheritdoc/>
        public TodoItem? Update(long id, TodoItem updatedItem)
        {
            var existingItem = GetById(id);
            if (existingItem == null)
            {
                return null; // Item not found
            }

            // Update properties of the existing item
            existingItem.Name = updatedItem.Name;
            existingItem.IsComplete = updatedItem.IsComplete;
            
            return existingItem;
        }

        /// <inheritdoc/>
        public bool Delete(long id)
        {
            var itemToRemove = GetById(id);
            if (itemToRemove == null)
            {
                return false; // Item not found
            }

            _todoItems.Remove(itemToRemove);
            return true;
        }
    }
}