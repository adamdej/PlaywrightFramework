using System;

public class UserCredentials
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class ErrorMessages
{
    public string InvalidCredentials { get; set; } = string.Empty;
    public string LockedOut { get; set; } = string.Empty;
    public string EmptyUsername { get; set; } = string.Empty;
    public string EmptyPassword { get; set; } = string.Empty;
}

public class UserDetails
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
}

public class UserProducts
{
    public string FirstProduct { get; set; } = string.Empty;
    public string SecondProduct { get; set; } = string.Empty;
}

public class TestData
{
    public UserCredentials ValidUser { get; set; } = new();
    public UserCredentials LockedOutUser { get; set; } = new();
    public UserCredentials InvalidUser { get; set; } = new();
    public UserCredentials EmptyUsername { get; set; } = new();
    public UserCredentials EmptyPassword { get; set; } = new();
    public ErrorMessages ErrorMessages { get; set; } = new();
    public UserDetails CheckoutUser { get; set; } = new();
    public UserProducts Products { get; set; } = new();
}