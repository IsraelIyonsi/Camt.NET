using Camt;

namespace ConsumerScenario;

/// <summary>
/// Reproduces a normal downstream consumer: a file-scoped namespace that is not
/// nested inside <c>Camt</c>, importing the library with <c>using Camt;</c>. This
/// locks in that the public entry point resolves to the class and not the namespace
/// (the CS0234 collision that shipped in 1.0.0).
/// </summary>
public class ConsumerScenarioTests
{
    [Fact]
    public void Parse_from_a_foreign_namespace_resolves_the_entry_class()
    {
        CamtDocument document = CamtStatement.Parse(Camt.Tests.Samples.Camt053);

        Assert.Single(document.Statements);
        Assert.Equal(CamtMessageType.BankToCustomerStatement, document.MessageType);
    }
}
