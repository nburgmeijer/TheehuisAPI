namespace test_api_theehuis.Models;

/// <summary>Een boeking in het theehuis.</summary>
public class Booking
{
    /// <summary>Het unieke ID van de boeking.</summary>
    public int Id { get; set; }
    /// <summary>De startdatum en -tijd van de boeking.</summary>
    public DateTime StartDate { get; set; }
    /// <summary>De einddatum en -tijd van de boeking.</summary>
    public DateTime EndDate { get; set; }
    /// <summary>Geeft aan of de boeking bevestigd is.</summary>
    public bool Booked { get; set; }
    /// <summary>Het maximale aantal gebruikers voor de boeking.</summary>
    public int MaxUsers { get; set; }

    /// <summary>Het ID van de gebruiker die aan de boeking gekoppeld is.</summary>
    public int UserId { get; set; }
}