using System.Diagnostics.CodeAnalysis;
using System.Xml;
using System.Xml.Linq;

namespace Camt;

/// <summary>
/// Entry point for parsing ISO 20022 bank statement XML (camt.053, camt.052, camt.054)
/// into a typed <see cref="CamtDocument"/>.
/// </summary>
public static class CamtStatement
{
    /// <summary>
    /// Parses an ISO 20022 camt XML string into a <see cref="CamtDocument"/>.
    /// </summary>
    /// <param name="xml">The XML payload as a string.</param>
    /// <returns>The parsed document.</returns>
    /// <exception cref="CamtParseException">The XML is malformed or is not a recognized camt message.</exception>
    public static CamtDocument Parse(string xml)
    {
        if (xml is null)
        {
            throw new CamtParseException("The XML input was null.");
        }

        XDocument doc;
        try
        {
            doc = XDocument.Parse(xml);
        }
        catch (XmlException ex)
        {
            throw new CamtParseException("The input was not well-formed XML.", ex);
        }

        return CamtParser.Parse(doc);
    }

    /// <summary>
    /// Parses ISO 20022 camt XML from a stream into a <see cref="CamtDocument"/>.
    /// </summary>
    /// <param name="xml">The stream containing the XML payload.</param>
    /// <returns>The parsed document.</returns>
    /// <exception cref="CamtParseException">The XML is malformed or is not a recognized camt message.</exception>
    public static CamtDocument Parse(Stream xml)
    {
        if (xml is null)
        {
            throw new CamtParseException("The XML input stream was null.");
        }

        XDocument doc;
        try
        {
            doc = XDocument.Load(xml);
        }
        catch (XmlException ex)
        {
            throw new CamtParseException("The input stream did not contain well-formed XML.", ex);
        }

        return CamtParser.Parse(doc);
    }

    /// <summary>
    /// Attempts to parse an ISO 20022 camt XML string without throwing.
    /// </summary>
    /// <param name="xml">The XML payload as a string.</param>
    /// <param name="doc">The parsed document when parsing succeeds; otherwise <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when parsing succeeds; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(string xml, [NotNullWhen(true)] out CamtDocument? doc)
    {
        try
        {
            doc = Parse(xml);
            return true;
        }
        catch (CamtParseException)
        {
            doc = null;
            return false;
        }
    }
}
