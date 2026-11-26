using System.Text.Json.Serialization;

namespace test_api_theehuis.Models;

/// <summary>Een gebruiker van het theehuis.</summary>
public class User
{
    /// <summary>Het unieke ID van de gebruiker.</summary>
    public int Id { get; set; }
    /// <summary>De voornaam van de gebruiker.</summary>
    public string? FirstName { get; set; } 
    /// <summary>De achternaam van de gebruiker.</summary>
    public string? LastName { get; set; }
    /// <summary>Het e-mailadres van de gebruiker.</summary>
    public string? Email { get; set; }
    /// <summary>De URL van de profielfoto van de gebruiker.</summary>
    public string? PhotoUrl { get; set; }
    /// <summary>Het telefoonnummer van de gebruiker.</summary>
    public string? PhoneNumber { get; set; }
    /// <summary>De rol van de gebruiker.</summary>
    public string? Role { get; set; }

    /// <summary>Het wachtwoord van de gebruiker; dit wordt gehasht opgeslagen.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Password
    {
        get;
        set
        {
            //hash the password before storing it
            if (value != null)
            {
                var hashedPassword = BCrypt.Net.BCrypt.HashPassword(value);
                field = hashedPassword;
            }
        }
    }
}