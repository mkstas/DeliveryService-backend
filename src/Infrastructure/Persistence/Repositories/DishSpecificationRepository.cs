using Domain.Abstractions.Repositories;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    /// <summary>
    /// Provides data access for dish specification entities.
    /// </summary>
    internal class DishSpecificationRepository(PersistenceDbContext context) : IDishSpecificationRepository
    {
        /// <summary>
        /// Creates dish specification async.
        /// </summary>
        /// <param name="dishSpecification">The dish specification.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task CreateDishSpecificationAsync(DishSpecification dishSpecification)
        {
            context.DishSpecifications.Add(dishSpecification);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.IsUniqueConstraintViolation())
            {
                throw new ConflictException<DishSpecification>(dishSpecification.Value);
            }
        }

        /// <summary>
        /// Gets dish specifications async.
        /// </summary>
        /// <returns>A task containing the list<dish specification>.</returns>
        public async Task<List<DishSpecification>> GetDishSpecificationsAsync()
        {
            return await context.DishSpecifications
                .Include(ds => ds.Dish)
                .Include(ds => ds.Specification)
                .ToListAsync();
        }

        /// <summary>
        /// Gets dish specification by id async.
        /// </summary>
        /// <param name="dishSpecificationId">The dish specification id.</param>
        /// <returns>A task containing the dish specification.</returns>
        public async Task<DishSpecification?> GetDishSpecificationByIdAsync(Guid dishSpecificationId)
        {
            return await context.DishSpecifications
                .Include(ds => ds.Dish)
                .Include(ds => ds.Specification)
                .FirstOrDefaultAsync(ds => ds.Id == dishSpecificationId);
        }

        /// <summary>
        /// Updates dish specification async.
        /// </summary>
        /// <param name="dishSpecification">The dish specification.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task UpdateDishSpecificationAsync(DishSpecification dishSpecification)
        {
            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.IsUniqueConstraintViolation())
            {
                throw new ConflictException<DishSpecification>(dishSpecification.Value);
            }
        }

        /// <summary>
        /// Removes dish specification async.
        /// </summary>
        /// <param name="dishSpecification">The dish specification.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task RemoveDishSpecificationAsync(DishSpecification dishSpecification)
        {
            context.DishSpecifications.Remove(dishSpecification);
            await context.SaveChangesAsync();
        }
    }
}
