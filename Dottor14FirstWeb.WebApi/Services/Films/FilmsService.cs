using Dottor14FirstWeb.Models;
using Npgsql;

namespace Dottor14FirstWeb.WebApi.Services.Films;

internal class FilmsService : IFilmsService
{
    private readonly string _connectionString = "Server=127.0.0.1;port=5433;Database=dvdrental;User Id=admin;Password=adminpass;";

    #region CREATE

    public async Task InsertAsync(Film film)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO film
                (
                 title,
                 description,
                 release_year,
                 language_id,
                 rental_duration,
                 rental_rate,
                 length,
                 replacement_cost,
                 rating,
                 special_features,
                 fulltext
                )
            VALUES
                (
                 @title,
                 @description,
                 @releaseYear,
                 @languageId,
                 @rentalDuration,
                 @rentalRate,
                 @length,
                 @replacementCost,
                 CAST(@rating as mpaa_rating),
                 @specialFeatures
                )
            RETURNING film_id;
            """;
        command.Parameters.AddWithValue("@title", film.Title);
        command.Parameters.AddWithValue("@description", film.Description ?? (Object)DBNull.Value);
        command.Parameters.AddWithValue("@releaseYear", film.ReleaseYear ?? (Object)DBNull.Value);
        command.Parameters.AddWithValue("@languageId", film.LanguageId);
        command.Parameters.AddWithValue("@rentalDuration", film.RentalDuration);
        command.Parameters.AddWithValue("@rentalRate", film.RentalRate);
        command.Parameters.AddWithValue("@length", film.Length ?? (Object)DBNull.Value);
        command.Parameters.AddWithValue("@replacementCost", film.ReplacementCost);
        command.Parameters.AddWithValue("@rating", film.Rating ?? (Object)DBNull.Value);
        command.Parameters.AddWithValue("@lastUpdate", film.LastUpdate);
        command.Parameters.AddWithValue("@specialFeatures", film.SpecialFeatures ?? (Object)DBNull.Value);

        film.FilmId = (int)(await command.ExecuteScalarAsync())!;
    }

    #endregion

    #region READ

    public async Task<IEnumerable<Film>> GetListAsync()
    {
        using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT *
            FROM film
            ORDER BY film_id
            """;

        using var reader = await command.ExecuteReaderAsync();

        return FilmsFromReader(reader);
    }

    public async Task<IEnumerable<Film>> GetListAsync(string title)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT *
            FROM film
            WHERE title LIKE @title
            """;
        command.Parameters.AddWithValue("@title", $"%{title}%");

        using var reader = await command.ExecuteReaderAsync();

        return FilmsFromReader(reader);
    }

    public async Task<Film?> GetByIdAsync(int id)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT *
            FROM film
            WHERE film_id = @id
            """;
        command.Parameters.AddWithValue(@"id", id);

        using var reader = await command.ExecuteReaderAsync();

        FilmFromReader(reader, out Film? film);
        return film;
    }

    public async Task<long> CountAsync()
    {
        using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT COUNT(*)
            FROM film
            """;

        return (long)(await command.ExecuteScalarAsync())!;
    }

    #endregion

    #region UPDATE

    public async Task UpdateAsync(Film film)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();

        film.LastUpdate = DateTime.Now;

        command.CommandText = """
            UPDATE film
            SET
                title = @title,
                description = @description,
                release_year = @releaseYear,
                language_id = @languageId,
                rental_duration = @rentalDuration,
                rental_rate = @rentalRate,
                length = @length,
                replacement_cost = @replacementCost,
                rating = @rating,
                last_update = @lastUpdate,
                special_features = @specialFeatures
            WHERE film_id = @filmId
            """;
        command.Parameters.AddWithValue("@filmId", film.FilmId);
        command.Parameters.AddWithValue("@title", film.Title);
        command.Parameters.AddWithValue("@description", film.Description ?? (Object)DBNull.Value);
        command.Parameters.AddWithValue("@releaseYear", film.ReleaseYear ?? (Object)DBNull.Value);
        command.Parameters.AddWithValue("@languageId", film.LanguageId);
        command.Parameters.AddWithValue("@rentalDuration", film.RentalDuration);
        command.Parameters.AddWithValue("@rentalRate", film.RentalRate);
        command.Parameters.AddWithValue("@length", film.Length ?? (Object)DBNull.Value);
        command.Parameters.AddWithValue("@replacementCost", film.ReplacementCost);
        command.Parameters.AddWithValue("@rating", film.Rating ?? (Object)DBNull.Value);
        command.Parameters.AddWithValue("@lastUpdate", film.LastUpdate);
        command.Parameters.AddWithValue("@specialFeatures", film.SpecialFeatures ?? (Object)DBNull.Value);

        await command.ExecuteNonQueryAsync();
    }

    #endregion

    #region DELETE

    public async Task DeleteAsync(int filmId)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = """
            DELETE FROM film
            WHERE film_id = @filmId
            """;
        command.Parameters.AddWithValue("@filmId", filmId);

        await command.ExecuteNonQueryAsync();
    }

    #endregion

    #region UTILITIES

    private int? GetNullableInt(Object value)
    {
        if (value == DBNull.Value) return null;
        return (int)value;
    }

    private short? GetNullableShort(Object value)
    {
        if (value == DBNull.Value) return null;
        return (short)value;
    }

    private bool FilmFromReader(NpgsqlDataReader reader, out Film? film)
    {
        bool result = reader.Read();
        film = null;
        if (result)
        {
            film = new();
            film.FilmId = (int)reader["film_id"];
            film.Title = (string)reader["Title"];
            film.Description = reader["Description"] as string;
            film.ReleaseYear = GetNullableInt(reader["release_year"]);
            film.LanguageId = (short)reader["language_id"];
            film.RentalDuration = (short)reader["rental_duration"];
            film.RentalRate = (decimal)reader["rental_rate"];
            film.Length = GetNullableShort(reader["length"]);
            film.ReplacementCost = (decimal)reader["replacement_cost"];
            film.Rating = reader["rating"] as string;
            film.LastUpdate = (DateTime)reader["last_update"];
            film.SpecialFeatures = reader["special_features"] as string[];
        }
        return result;
    }

    private IEnumerable<Film> FilmsFromReader(NpgsqlDataReader reader)
    {
        List<Film> films = [];
        while (FilmFromReader(reader, out Film? film))
        {
            films.Add(film!);
        }
        return films;
    }

    #endregion
}