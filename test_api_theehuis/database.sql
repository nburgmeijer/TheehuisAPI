CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FirstName TEXT,
    LastName TEXT,
    Email TEXT,
    PhotoUrl TEXT,
    PhoneNumber TEXT,
    Role TEXT,
    Password TEXT
);

CREATE TABLE IF NOT EXISTS Bookings (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    StartDate TEXT NOT NULL,
    EndDate TEXT NOT NULL,
    Booked INTEGER NOT NULL,
    MaxUsers INTEGER NOT NULL
);

CREATE TABLE IF NOT EXISTS BookingUsers (
    BookingId INTEGER NOT NULL,
    UserId INTEGER NOT NULL,
    PRIMARY KEY (BookingId, UserId),
    FOREIGN KEY (BookingId) REFERENCES Bookings (Id) ON DELETE CASCADE,
    FOREIGN KEY (UserId) REFERENCES Users (Id) ON DELETE CASCADE
);

INSERT INTO Users (FirstName, LastName, Email, Role, Password)
SELECT 'Admin', 'Theehuis', 'admin@theehuis.local', 'admin', @AdminPasswordHash
WHERE NOT EXISTS (
    SELECT 1 FROM Users WHERE Email = 'admin@theehuis.local'
);

INSERT INTO Users (FirstName, LastName, Email, Role, Password)
SELECT 'Demo', 'Gebruiker', 'user@theehuis.local', 'user', @UserPasswordHash
WHERE NOT EXISTS (
    SELECT 1 FROM Users WHERE Email = 'user@theehuis.local'
);
