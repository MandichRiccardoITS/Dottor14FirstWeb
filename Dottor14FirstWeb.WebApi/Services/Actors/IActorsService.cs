using Dottor14FirstWeb.Models;

namespace Dottor14FirstWeb.WebApi.Services.Actor;

/// <summary>
/// interfaccia per il servizio degli attori che definisce i metodi per gestire gli attori
/// </summary>
public interface IActorsService
{
    /// <summary>
    /// Asynchronously retrieves the total number of items.
    /// </summary>
    /// <remarks>Use this method to obtain the count of items without blocking the calling thread. This is
    /// particularly useful in scenarios such as pagination or when displaying summary information in user
    /// interfaces.</remarks>
    /// <returns>A task that represents the asynchronous operation. The task result contains the total count of items as a long
    /// integer.</returns>
    Task<long> CountAsync();
    /// <summary>
    /// Asynchronously deletes the actor with the specified identifier.
    /// </summary>
    /// <remarks>Throws an exception if no actor with the specified identifier exists.</remarks>
    /// <param name="actorId">The unique identifier of the actor to delete. Must be a positive integer.</param>
    /// <returns>A task that represents the asynchronous delete operation.</returns>
    Task<bool> DeleteAsync(int actorId);
    /// <summary>
    /// Asynchronously retrieves an actor by its unique identifier.
    /// </summary>
    /// <param name="id">the unique identifier of the actor</param>
    /// <returns>a task that represents the actor</returns>
    Task<Actor?> GetByIdAsync(int id);
    /// <summary>
    /// Asynchronously retrieves a list of all actors.
    /// </summary>
    /// <returns>A task that represent a list of actors</returns>
    Task<IEnumerable<Actor>> GetListAsync();
    /// <summary>
    /// Asynchronously retrieves a collection of actors filtered by the specified name and surname.
    /// </summary>
    /// <remarks>The search is performed using a case-insensitive comparison. Ensure that the filter values
    /// are properly formatted to achieve the desired results.</remarks>
    /// <param name="filterName">The name to use as a filter when searching for actors. This parameter cannot be null or empty.</param>
    /// <param name="filterSurname">The surname to use as a filter when searching for actors. This parameter cannot be null or empty.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains an enumerable collection of actors
    /// that match the specified filters. The collection is empty if no actors match the criteria.</returns>
    Task<IEnumerable<Actor>> GetListAsync(string filterName, string filterSurname);
    /// <summary>
    /// Inserts a new actor into the data store asynchronously.
    /// </summary>
    /// <remarks>This method performs the insertion in a non-blocking manner. Ensure that the actor instance
    /// is properly initialized before calling this method.</remarks>
    /// <param name="actor">The actor to insert. Cannot be null and must contain valid values for all required properties.</param>
    /// <returns>A task that represents the asynchronous insert operation.</returns>
    Task InsertAsync(Actor actor);
    /// <summary>
    /// Asynchronously updates the specified actor in the data store.
    /// </summary>
    /// <remarks>This method performs the update operation without blocking the calling thread. Callers can
    /// await the returned task to ensure the update has completed.</remarks>
    /// <param name="actor">The actor to update. This parameter cannot be null.</param>
    /// <returns>A task that represents the asynchronous update operation.</returns>
    Task<bool> UpdateAsync(Actor actor);
}