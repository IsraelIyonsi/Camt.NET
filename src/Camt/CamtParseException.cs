namespace Camt;

/// <summary>
/// Thrown when an XML payload cannot be recognized or parsed as a supported ISO 20022 camt message.
/// </summary>
public sealed class CamtParseException : Exception
{
    /// <summary>
    /// Creates a new <see cref="CamtParseException"/> with a descriptive message.
    /// </summary>
    /// <param name="message">A human-readable description of the parse failure.</param>
    public CamtParseException(string message) : base(message)
    {
    }

    /// <summary>
    /// Creates a new <see cref="CamtParseException"/> wrapping an underlying cause.
    /// </summary>
    /// <param name="message">A human-readable description of the parse failure.</param>
    /// <param name="innerException">The underlying exception that caused the failure.</param>
    public CamtParseException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
