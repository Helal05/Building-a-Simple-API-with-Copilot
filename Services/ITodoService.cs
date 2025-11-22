using TodoApiProject.Models;

namespace TodoApiProject.Services
{
    /// <summary>
    /// Defines the contract for To-Do item data operations (CRUD).
    /// </summary>
    public interface ITodoService
    {
        /// <summary>
        /// Retrieves all To-Do items.
        /// </summary>
        /// <returns>A list of all TodoItem objects.</returns>
        List<TodoItem> GetAll();

        /// <summary>
        /// Retrieves a specific To-Do item by its unique identifier.
        /// </summary>
        /// <param name="id">The unique ID of the item.</param>
        /// <returns>The TodoItem if found, otherwise null.</returns>
        TodoItem? GetById(long id);

        /// <summary>
        /// Adds a new To-Do item to the storage.
        /// </summary>
        /// <param name="item">The item to be added.</param>
        /// <returns>The added TodoItem with the newly assigned ID.</returns>
        TodoItem Add(TodoItem item);

        /// <summary>
        /// Updates an existing To-Do item.
        /// </summary>
        /// <param name="id">The ID of the item to update.</param>
        /// <param name="updatedItem">The item with new data.</param>
        /// <returns>The updated TodoItem if successful, otherwise null.</returns>
        TodoItem? Update(long id, TodoItem updatedItem);

        /// <summary>
        /// Deletes a To-Do item by its unique identifier.
        /// </summary>
        /// <param name="id">The ID of the item to delete.</param>
        /// <returns>True if the item was deleted, false otherwise.</returns>
        bool Delete(long id);
    }
}