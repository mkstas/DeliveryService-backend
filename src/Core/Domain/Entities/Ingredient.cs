using System.Text.Json.Serialization;
using Domain.Abstractions;
using Domain.Helpers;

namespace Domain.Entities
{
    /// <summary>
    /// Represents an ingredient within the system.
    /// </summary>
    public class Ingredient : BaseEntity
    {
        /// <summary>
        /// The name of the ingredient.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Ingredient"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        [JsonConstructor]
        private Ingredient(string name)
        {
            Id = Guid.Empty;
            Name = name;
        }

        /// <summary>
        /// Creates a new <see cref="Ingredient"/> instance.
        /// </summary>
        /// <param name="name">Must not be null or empty.</param>
        /// <returns>A new <see cref="Ingredient"/> instance.</returns>
        public static Ingredient Create(string name)
        {
            ValidationHelper.CheckNotNullOrEmpty(name, nameof(name));

            return new(name);
        }

        /// <summary>
        /// Changes the name of the ingredient.
        /// </summary>
        /// <param name="newName">The new name to assign to the ingredient.</param>
        public void ChangeName(string newName)
        {
            ValidationHelper.CheckNotNullOrEmpty(newName, nameof(newName));

            Name = newName;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
