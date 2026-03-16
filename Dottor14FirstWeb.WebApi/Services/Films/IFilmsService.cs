using Dottor14FirstWeb.Models;

namespace Dottor14FirstWeb.WebApi.Services.Films
{
	internal interface IFilmsService
	{
		/// <summary>
		/// Asynchronously retrieves the total number of items available.
		/// </summary>
		/// <remarks>Use this method to obtain the total count of items without loading all items into
		/// memory. This is particularly useful for scenarios such as pagination or displaying summary
		/// information.</remarks>
		/// <returns>A task that represents the asynchronous operation. The task result contains the total count of items as a
		/// long.</returns>
		Task<long> CountAsync();
		/// <summary>
		/// Asynchronously deletes a film by its unique identifier.
		/// </summary>
		/// <param name="filmId">the film to delete</param>
		/// <returns></returns>
		Task DeleteAsync(int filmId);
		/// <summary>
		/// Retrieves a film that matches the specified unique identifier.
		/// </summary>
		/// <remarks>This method returns null if no film with the specified identifier exists.</remarks>
		/// <param name="id">The unique identifier of the film to retrieve. Must be a positive integer.</param>
		/// <returns>A task that represents the asynchronous operation. The task result contains the film if found; otherwise,
		/// null.</returns>
		Task<Film?> GetByIdAsync(int id);
		/// <summary>
		/// Asynchronously retrieves a collection of films available in the system.
		/// </summary>
		/// <remarks>This method performs an asynchronous operation. Ensure that the calling code awaits
		/// the returned task or otherwise handles asynchronous execution appropriately.</remarks>
		/// <returns>A task that represents the asynchronous operation. The task result contains an enumerable collection of <see
		/// cref="Film"/> objects. The collection is empty if no films are found.</returns>
		Task<IEnumerable<Film>> GetListAsync();
		/// <summary>
		/// Asynchronously retrieves a collection of films that match the specified title.
		/// </summary>
		/// <remarks>The search is case-insensitive and may return results from a cached source if
		/// available.</remarks>
		/// <param name="title">The title of the film to search for. This parameter cannot be null or empty.</param>
		/// <returns>A task that represents the asynchronous operation. The task result contains an enumerable collection of <see
		/// cref="Film"/> objects that match the specified title. The collection is empty if no films are found.</returns>
		Task<IEnumerable<Film>> GetListAsync(string title);
		/// <summary>
		/// Inserts a new film record into the data store asynchronously.
		/// </summary>
		/// <remarks>This method performs the insertion in a non-blocking manner, allowing the calling thread to
		/// continue execution while the operation completes. Ensure that the film object is properly initialized before
		/// calling this method.</remarks>
		/// <param name="film">The film to insert. Cannot be null and must contain valid values for all required properties.</param>
		/// <returns>A task that represents the asynchronous insert operation.</returns>
		Task InsertAsync(Film film);
		/// <summary>
		/// Asynchronously updates the specified film with new information.
		/// </summary>
		/// <remarks>Call this method to persist changes to an existing film. Ensure that the film object accurately
		/// reflects the desired state before calling this method. The update is performed asynchronously and may not complete
		/// immediately.</remarks>
		/// <param name="film">The film object containing the updated data. Cannot be null. All required properties must be set to valid values.</param>
		/// <returns>A task that represents the asynchronous update operation.</returns>
		Task UpdateAsync(Film film);
	}
}