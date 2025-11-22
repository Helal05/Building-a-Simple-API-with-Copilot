using Microsoft.AspNetCore.Mvc;
using TodoApiProject.Models;
using TodoApiProject.Services;

[Route("api/[controller]")] // Sets the base route (e.g., /api/TodoItems)
[ApiController]
public class TodoItemsController : ControllerBase
{
    private readonly ITodoService _todoService;

    /// <summary>
    /// Controller constructor: Uses Dependency Injection to receive the ITodoService implementation.
    /// </summary>
    /// <param name="todoService">The injected service instance.</param>
    public TodoItemsController(ITodoService todoService)
    {
        _todoService = todoService;
    }

    // =========================================================================
    // 1. GET (Read All)
    // =========================================================================

    /// <summary>
    /// Retrieves a list of all To-Do items.
    /// Route: GET /api/TodoItems
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<TodoItem>> GetTodoItems()
    {
        return Ok(_todoService.GetAll());
    }

    // =========================================================================
    // 2. GET (Read One)
    // =========================================================================

    /// <summary>
    /// Retrieves a specific To-Do item by ID.
    /// Route: GET /api/TodoItems/{id}
    /// </summary>
    /// <param name="id">The ID of the item to retrieve.</param>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<TodoItem> GetTodoItem(long id)
    {
        var todoItem = _todoService.GetById(id);

        if (todoItem == null)
        {
            // Returns HTTP 404 Not Found if the item doesn't exist.
            return NotFound();
        }

        return Ok(todoItem);
    }

    // =========================================================================
    // 3. POST (Create)
    // =========================================================================

    /// <summary>
    /// Creates a new To-Do item.
    /// Route: POST /api/TodoItems
    /// </summary>
    /// <param name="todoItem">The new item data from the request body.</param>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<TodoItem> PostTodoItem(TodoItem todoItem)
    {
        // Simple validation check
        if (todoItem == null || string.IsNullOrWhiteSpace(todoItem.Name))
        {
            return BadRequest("Task name is required.");
        }

        var newItem = _todoService.Add(todoItem);

        // Returns HTTP 201 Created with the location of the new resource.
        return CreatedAtAction(nameof(GetTodoItem), new { id = newItem.Id }, newItem);
    }

    // =========================================================================
    // 4. PUT (Update)
    // =========================================================================

    /// <summary>
    /// Updates an existing To-Do item.
    /// Route: PUT /api/TodoItems/{id}
    /// </summary>
    /// <param name="id">The ID of the item to update (from the route).</param>
    /// <param name="todoItem">The updated item data (from the request body).</param>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult PutTodoItem(long id, TodoItem todoItem)
    {
        // Ensure the ID in the route matches the ID in the body (a standard API practice).
        if (id != todoItem.Id)
        {
            return BadRequest("Route ID does not match item ID in the request body.");
        }
        
        var updatedItem = _todoService.Update(id, todoItem);

        if (updatedItem == null)
        {
            // Returns HTTP 404 Not Found if the item doesn't exist.
            return NotFound();
        }

        // Returns HTTP 204 No Content for a successful update operation.
        return NoContent();
    }

    // =========================================================================
    // 5. DELETE (Delete)
    // =========================================================================

    /// <summary>
    /// Deletes a specific To-Do item by ID.
    /// Route: DELETE /api/TodoItems/{id}
    /// </summary>
    /// <param name="id">The ID of the item to delete.</param>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DeleteTodoItem(long id)
    {
        var result = _todoService.Delete(id);

        if (!result)
        {
            // Returns HTTP 404 Not Found if the item was not found for deletion.
            return NotFound();
        }

        // Returns HTTP 204 No Content for a successful deletion operation.
        return NoContent();
    }
}