using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using test_api_theehuis.Models;

namespace test_api_theehuis.Controllers;

/// <summary>Beheert boekingen en de gebruikers die eraan gekoppeld zijn.</summary>
[ApiController]
[Route("api/bookings")]
public class BookingController : ControllerBase
{
    private readonly SqliteConnection _connection;

    /// <summary>Maakt een boekingscontroller voor de opgegeven databaseverbinding.</summary>
    /// <param name="connection">De verbinding met de SQLite-database.</param>
    public BookingController(SqliteConnection connection)
    {
        _connection = connection;
    }

    /// <summary>Haalt alle boekingen op.</summary>
    /// <response code="200">Retourneert de lijst met boekingen.</response>
    [AllowAnonymous]
    [HttpGet]
    public ActionResult<IEnumerable<Booking>> GetAllBookings()
    {
        // Dapper vult voor ieder resultaat een Booking-object met de geselecteerde kolommen.
        var bookings = _connection.Query<Booking>(
            """
            SELECT b.Id, b.StartDate, b.EndDate, b.Booked, b.MaxUsers,
                   (SELECT UserId FROM BookingUsers WHERE BookingId = b.Id LIMIT 1) AS UserId
            FROM Bookings b;
            """).ToList();

        return Ok(bookings);
    }

    /// <summary>Haalt een boeking op aan de hand van het boekings-ID.</summary>
    /// <param name="id">Het ID van de boeking.</param>
    /// <response code="200">Retourneert de gevonden boeking.</response>
    /// <response code="404">Er bestaat geen boeking met dit ID.</response>
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public ActionResult<Booking> GetBookingById(int id)
    {
        var booking = _connection.QuerySingleOrDefault<Booking>(
            """
            SELECT b.Id, b.StartDate, b.EndDate, b.Booked, b.MaxUsers,
                   (SELECT UserId FROM BookingUsers WHERE BookingId = b.Id LIMIT 1) AS UserId
            FROM Bookings b
            WHERE b.Id = @Id;
            """,
            new { Id = id });

        if (booking is null)
            return NotFound();

        return Ok(booking);
    }

    /// <summary>Haalt alle gebruikers van een boeking op.</summary>
    /// <param name="id">Het ID van de boeking.</param>
    /// <response code="200">Retourneert de gebruikers van de boeking.</response>
    /// <response code="404">Er bestaat geen boeking met dit ID.</response>
    [AllowAnonymous]
    [HttpGet("{id:int}/users")]
    public ActionResult<IEnumerable<User>> GetBookingUsers(int id)
    {
        var bookingExists = _connection.ExecuteScalar<bool>(
            "SELECT EXISTS(SELECT 1 FROM Bookings WHERE Id = @Id);", new { Id = id });

        if (!bookingExists)
            return NotFound();

        return Ok(GetUsers(id));
    }

    /// <summary>Maakt een nieuwe boeking aan.</summary>
    /// <param name="booking">De boekingsgegevens en het ID van een bestaande gebruiker.</param>
    /// <response code="201">De boeking is aangemaakt.</response>
    /// <response code="404">Er bestaat geen gebruiker met het opgegeven ID.</response>
    /// <response code="500">De boeking of gebruikerskoppeling kon niet worden aangemaakt.</response>
    [HttpPost]
    public ActionResult<int> CreateBooking(Booking booking)
    {
        // Controleer eerst dat de gebruiker bestaat, zodat we geen boeking zonder geldige koppeling maken.
        var userExists = _connection.ExecuteScalar<bool>(
            "SELECT EXISTS(SELECT 1 FROM Users WHERE Id = @Id);",
            new { Id = booking.UserId });

        if (!userExists)
            return NotFound("Er bestaat geen gebruiker met dit ID.");

        // Maak de boeking aan en haal het nieuwe ID terug uit SQLite.
        var bookingId = _connection.QuerySingleOrDefault<int?>(
            """
            INSERT INTO Bookings (StartDate, EndDate, Booked, MaxUsers)
            VALUES (@StartDate, @EndDate, @Booked, @MaxUsers)
            RETURNING Id;
            """, new { booking.StartDate, booking.EndDate, booking.Booked, booking.MaxUsers });

        if (bookingId is null)
            return Problem("De boeking kon niet worden aangemaakt.");

        // De koppeltabel slaat alleen de ID's op, niet een kopie van de gebruiker.
        var affectedRows = _connection.Execute(
            """
            INSERT INTO BookingUsers (BookingId, UserId)
            VALUES (@BookingId, @UserId);
            """, new { BookingId = bookingId, booking.UserId });

        if (affectedRows != 1)
            return Problem("De gebruiker kon niet aan de boeking worden gekoppeld.");

        return CreatedAtAction(nameof(GetBookingById), new { id = bookingId }, new { id = bookingId });
    }

    /// <summary>Verwijdert een boeking.</summary>
    /// <param name="id">Het ID van de te verwijderen boeking.</param>
    /// <response code="200">De boeking is verwijderd; retourneert een successtatus.</response>
    /// <response code="404">Er bestaat geen boeking met dit ID.</response>
    [HttpDelete("{id:int}")]
    public IActionResult DeleteBooking(int id)
    {
        var affectedRows = _connection.Execute(
            "DELETE FROM Bookings WHERE Id = @Id;", new { Id = id });

        if (affectedRows == 0)
            return NotFound();

        return Ok(new { success = true });
    }

    /// <summary>Werkt de gegevens van een boeking bij.</summary>
    /// <param name="id">Het ID van de bij te werken boeking.</param>
    /// <param name="booking">De bijgewerkte gegevens van de boeking.</param>
    /// <response code="204">De boeking is bijgewerkt.</response>
    /// <response code="404">Er bestaat geen boeking met dit ID.</response>
    [HttpPut("{id:int}")]
    public IActionResult UpdateBooking(int id, Booking booking)
    {
        // Controleer dat de gebruiker bestaat voordat we de boeking of koppeling wijzigen.
        var userExists = _connection.ExecuteScalar<bool>(
            "SELECT EXISTS(SELECT 1 FROM Users WHERE Id = @Id);",
            new { Id = booking.UserId });

        if (!userExists)
            return NotFound("Er bestaat geen gebruiker met dit ID.");

        var affectedRows = _connection.Execute(
            """
            UPDATE Bookings
            SET StartDate = @StartDate, EndDate = @EndDate,
                Booked = @Booked, MaxUsers = @MaxUsers
            WHERE Id = @Id;
            """, new { Id = id, booking.StartDate, booking.EndDate, booking.Booked, booking.MaxUsers });

        if (affectedRows == 0)
            return NotFound();

        // Vervang de bestaande koppeling door de gebruiker die in het verzoek staat.
        _connection.Execute(
            "DELETE FROM BookingUsers WHERE BookingId = @Id;",
            new { Id = id });
        _connection.Execute(
            """
            INSERT INTO BookingUsers (BookingId, UserId)
            VALUES (@BookingId, @UserId);
            """, new { BookingId = id, booking.UserId });

        return NoContent();
    }

    private List<User> GetUsers(int bookingId)
    {
        return _connection.Query<User>(
            """
            SELECT u.Id, u.FirstName, u.LastName, u.Email, u.PhotoUrl, u.PhoneNumber, u.Role
            FROM Users u
            INNER JOIN BookingUsers bu ON bu.UserId = u.Id
            WHERE bu.BookingId = @BookingId;
            """, new { BookingId = bookingId }).ToList();
    }

}
