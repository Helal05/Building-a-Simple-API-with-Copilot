using System.ComponentModel.DataAnnotations;

namespace TodoApiProject.Models
{
    /// <summary>
    /// Represents a single task item in the To-Do list application.
    /// This model is used for data transfer (serialization/deserialization).
    /// </summary>
    public class TodoItem
    {
        /// <summary>
        /// Gets or sets the unique identifier for the To-Do item.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the name or description of the task.
        /// The '?' indicates this property can be null (nullable reference type).
        /// </summary>
        [Required]
        public string? Name { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the task has been completed.
        /// </summary>
        public bool IsComplete { get; set; }
    }
}