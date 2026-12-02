using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using test_api_theehuis.Models;

namespace test_api_theehuis.Controllers;

/// <summary>Beheert gebruikers en de boekingen die aan hen gekoppeld zijn.</summary>
[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly SqliteConnection _connection;
    
    /// <summary>Maakt een gebruikerscontroller voor de opgegeven databaseverbinding.</summary>
    /// <param name="connection">De verbinding met de SQLite-database.</param>
    public UserController(SqliteConnection connection)
    {
        _connection = connection;
    }

    /// <summary>Haalt alle gebruikers op.</summary>
    /// <response code="200">Retourneert de lijst met gebruikers.</response>
    [AllowAnonymous]
    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAllUsers()
    {
        var users = _connection.Query<User>(
            """
            SELECT Id, FirstName, LastName, Email, PhotoUrl, PhoneNumber, Role
            FROM Users;
            """).ToList();

        return Ok(users);
    }

    /// <summary>Haalt een gebruiker op aan de hand van het gebruikers-ID.</summary>
    /// <param name="id">Het ID van de gebruiker.</param>
    /// <response code="200">Retourneert de gevonden gebruiker.</response>
    /// <response code="404">Er bestaat geen gebruiker met dit ID.</response>
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public ActionResult<User> GetUserById(int id)
    {
        var user = _connection.QuerySingleOrDefault<User>(
            """
            SELECT Id, FirstName, LastName, Email, PhotoUrl, PhoneNumber, Role
            FROM Users
            WHERE Id = @Id;
            """, new { Id = id });

        if (user is null)
            return NotFound();

        return Ok(user);
    }

    /// <summary>Haalt alle boekingen van een gebruiker op.</summary>
    /// <param name="id">Het ID van de gebruiker.</param>
    /// <response code="200">Retourneert de boekingen van de gebruiker.</response>
    /// <response code="404">Er bestaat geen gebruiker met dit ID.</response>
    [AllowAnonymous]
    [HttpGet("{id:int}/bookings")]
    public ActionResult<IEnumerable<Booking>> GetUserBookings(int id)
    {
        var userExists = _connection.ExecuteScalar<bool>(
            "SELECT EXISTS(SELECT 1 FROM Users WHERE Id = @Id);", new { Id = id });

        if (!userExists)
            return NotFound();

        return Ok(GetBookings(id));
    }

    /// <summary>Maakt een nieuwe gebruiker aan.</summary>
    /// <param name="user">De gegevens van de nieuwe gebruiker.</param>
    /// <response code="201">De gebruiker is aangemaakt.</response>
    [HttpPost]
    public ActionResult<int> CreateUser(User user)
    {
        var userId = _connection.QuerySingle<int>(
            """
            INSERT INTO Users (FirstName, LastName, Email, PhotoUrl, PhoneNumber, Role, Password)
            VALUES (@FirstName, @LastName, @Email, @PhotoUrl, @PhoneNumber, @Role, @Password)
            RETURNING Id;
            """, user);

        return CreatedAtAction(nameof(GetUserById), new { id = userId }, new { id = userId });
    }

    /// <summary>Verwijdert een gebruiker.</summary>
    /// <param name="id">Het ID van de te verwijderen gebruiker.</param>
    /// <response code="200">De gebruiker is verwijderd; retourneert een successtatus.</response>
    /// <response code="404">Er bestaat geen gebruiker met dit ID.</response>
    [HttpDelete("{id:int}")]
    public IActionResult DeleteUser(int id)
    {
        var affectedRows = _connection.Execute(
            "DELETE FROM Users WHERE Id = @Id", new { Id = id });

        if (affectedRows == 0)
            return NotFound();

        return Ok(new { success = true });
    }

    /// <summary>Werkt de gegevens van een gebruiker bij.</summary>
    /// <param name="id">Het ID van de bij te werken gebruiker.</param>
    /// <param name="user">De bijgewerkte gegevens van de gebruiker.</param>
    /// <response code="204">De gebruiker is bijgewerkt.</response>
    /// <response code="404">Er bestaat geen gebruiker met dit ID.</response>
    [HttpPut("{id:int}")]
    public IActionResult UpdateUser(int id, User user)
    {
        var affectedRows = _connection.Execute(
            """
            UPDATE Users
            SET FirstName = @FirstName, LastName = @LastName, Email = @Email,
                PhotoUrl = @PhotoUrl, PhoneNumber = @PhoneNumber, Role = @Role,
                Password = COALESCE(@Password, Password)
            WHERE Id = @Id;
            """,
            new
            {
                Id = id, user.FirstName, user.LastName, user.Email, user.PhotoUrl,
                user.PhoneNumber, user.Role, user.Password
            });

        if (affectedRows == 0)
            return NotFound();

        return NoContent();
    }

    private List<Booking> GetBookings(int userId)
    {
        return _connection.Query<Booking>(
            """
            SELECT b.Id, b.StartDate, b.EndDate, b.Booked, b.MaxUsers
            FROM Bookings b
            INNER JOIN BookingUsers bu ON bu.BookingId = b.Id
            WHERE bu.UserId = @UserId;
            """, new { UserId = userId }).ToList();
    }
}
