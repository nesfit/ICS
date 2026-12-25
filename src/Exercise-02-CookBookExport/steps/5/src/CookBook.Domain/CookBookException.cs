namespace CookBook.Domain;

/// <summary>
/// A business rule was broken. The message is meant for the user.
/// </summary>
public class CookBookException(string message, Exception? innerException = null)
    : Exception(message, innerException);
