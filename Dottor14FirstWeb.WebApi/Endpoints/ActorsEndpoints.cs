using Dottor14FirstWeb.Models;
using Dottor14FirstWeb.WebApi.Services.Actor;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Dottor14FirstWeb.WebApi.Endpoints;

/// <summary>
/// Gli endpoint dell'attore
/// </summary>
public static class ActorsEndpoints
{
    /// <summary>AURA</summary>
    public static void MapActorsEndpoints(this IEndpointRouteBuilder route)
    {
        var group = route.MapGroup("/api/actors")
                         .WithTags("Actors");

        group.MapGet("", GetActorsAsync)
             .WithName("GetList");

        group.MapGet("{id:int}", GetActorAsync)
             .WithName("GetByID");

        group.MapPost("", InsertActorAsync)
             .WithName("InsertActor");
        group.MapPut("{id:int}", UpdateActorAsync)
     .WithName("UpdateActor");

        group.MapDelete("{id:int}", DeleteActorAsync)
             .WithName("DeleteActor");
    }

    /// <summary>
    ///     Ritorna la lista di attori
    /// </summary>
    /// <returns>La lista degli attori</returns>
    public static async Task<Ok<IEnumerable<Actor>>> GetActorsAsync(IActorsService srvc)
    {
        return TypedResults.Ok(await srvc.GetListAsync());
    }

    /// <summary>
    /// Ritorna un attore dato il suo ID
    /// </summary>
    /// <param name="id">L'id dell'attore</param>
    /// <param name="srvc">Il servizio per accedere agli attori</param>
    /// <returns>L'attore oppure un NotFound</returns>
    public static async Task<Results<Ok<Actor>, NotFound>> GetActorAsync(int id, IActorsService srvc)
    {
        var actor = await srvc.GetByIdAsync(id);
        if (actor is null) return TypedResults.NotFound();

        return TypedResults.Ok(actor);
    }

    /// <summary>
    /// Inserts a new actor asynchronously and returns a result containing the created actor and its URI.
    /// </summary>
    /// <remarks>This method performs an asynchronous operation to add the specified actor to the system.
    /// Ensure that the actor's properties meet all required validation criteria before invoking this method.</remarks>
    /// <param name="actor">The actor to insert. Cannot be null. The actor's properties should be set to valid values before calling this
    /// method.</param>
    /// <param name="srvc">The service used to perform the actor insertion. Must be initialized and capable of persisting the actor.</param>
    /// <returns>A Created result containing the URI of the newly created actor and the actor object itself.</returns>
    public static async Task<Created<Actor>> InsertActorAsync(Actor actor, IActorsService srvc)
    {
        await srvc.InsertAsync(actor);

        return TypedResults.Created($"/api/actors/{actor.Id}", actor);
    }

    /// <summary>
    /// Aggiorna i dati di un attore
    /// </summary>
    /// <param name="id">L'id dell'attore da modificare</param>
    /// <param name="actor">I dati dell'attore</param>
    public static async Task<Results<NoContent, NotFound>> UpdateActorAsync(
                                                        int id,
                                                        Actor actor,
                                                        IActorsService srvc)
    {
        actor.Id = id;
        bool result = await srvc.UpdateAsync(actor);

        return result ? TypedResults.NoContent() : TypedResults.NotFound();
    }

    /// <summary>
    /// Cancella un attore
    /// </summary>
    /// <param name="id">L'id dell'attore</param>
    public static async Task<Results<NoContent, NotFound>> DeleteActorAsync(
                                                        int id,
                                                        IActorsService srvc)
    {
        var dbActor = await srvc.GetByIdAsync(id);
        if (dbActor is null) return TypedResults.NotFound();

        await srvc.DeleteAsync(id);

        return TypedResults.NoContent();
    }
}