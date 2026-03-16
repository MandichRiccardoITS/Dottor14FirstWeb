using Dottor14FirstWeb.Models;
using Npgsql;

namespace Dottor14FirstWeb.WebApi.Services.Actor;

class ActorsService : IActorsService
{
    private readonly string _connectionString;
    private readonly ILogger<ActorsService> _logger;

    public ActorsService(IConfiguration configuration,
                         ILogger<ActorsService> logger)
    {
        _connectionString = configuration.GetConnectionString("db")!;
        _logger = logger;
    }
    public async Task InsertAsync(Actor actor)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO actor
                (first_name, last_name)
            VALUES
                (@firstName, @lastName)
            RETURNING actor_id;
            """;
        command.Parameters.AddWithValue("@firstName", actor.FirstName);
        command.Parameters.AddWithValue("@lastName", actor.LastName);

        actor.Id = (int)(await command.ExecuteScalarAsync())!;
    }

    public async Task<IEnumerable<Actor>> GetListAsync()
    {
        using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT
                actor_id,
                first_name,
                last_name,
                last_update
            FROM actor;
            """;

        using var reader = await command.ExecuteReaderAsync();

        List<Actor> actors = [];

        while (reader.Read())
        {
            actors.Add(new()
            {
                Id = (int)reader["actor_id"],
                FirstName = (string)reader["first_name"],
                LastUpdate = (DateTime)reader["last_update"],
                LastName = (string)reader["last_name"]
            });
        }

        return actors;
    }

    public async Task<IEnumerable<Actor>> GetListAsync(string filterName, string filterSurname)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT
                actor_id,
                first_name,
                last_name,
                last_update
            FROM actor
            WHERE
                first_name LIKE @filterName
                AND last_name LIKE @filterSurname
            """;
        command.Parameters.AddWithValue("@filterName", $"%{filterName}%");
        command.Parameters.AddWithValue("@filterSurname", $"%{filterSurname}%");

        using var reader = await command.ExecuteReaderAsync();

        List<Actor> actors = [];

        while (reader.Read())
        {
            actors.Add(new()
            {
                Id = (int)reader["actor_id"],
                FirstName = (string)reader["first_name"],
                LastUpdate = (DateTime)reader["last_update"],
                LastName = (string)reader["last_name"]
            });
        }

        return actors;
    }

    public async Task<Actor?> GetByIdAsync(int id)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT
                actor_id,
                first_name,
                last_name,
                last_update
            FROM actor
            WHERE
                actor_id = @id;
            """;
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync();

        if (reader.Read()) return new()
        {
            Id = (int)reader["actor_id"],
            FirstName = (string)reader["first_name"],
            LastUpdate = (DateTime)reader["last_update"],
            LastName = (string)reader["last_name"]
        };

        return null;
    }

    public async Task<long> CountAsync()
    {
        using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT COUNT(*)
            FROM actor
            """;

        return (long)command.ExecuteScalar()!;
    }
    public async Task<bool> UpdateAsync(Actor actor)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE actor
            SET
                first_name = @firstName,
                last_name = @lastName,
                last_update = now()
            WHERE
                actor_id = @id
            """;
        command.Parameters.AddWithValue("@id", actor.Id);
        command.Parameters.AddWithValue("@firstName", actor.FirstName);
        command.Parameters.AddWithValue("@lastName", actor.LastName);

        actor.LastUpdate = DateTime.Now;

        int records = await command.ExecuteNonQueryAsync();

        return records > 0;
    }
    public async Task<bool> DeleteAsync(int actorId)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = """
            DELETE FROM
                actor
            WHERE
                actor_id = @id
            """;
        command.Parameters.AddWithValue("@id", actorId);

        int record = await command.ExecuteNonQueryAsync();

        return record > 0;
    }
}