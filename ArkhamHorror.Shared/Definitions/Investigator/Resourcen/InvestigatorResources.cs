namespace ArkhamHorror.Shared.Definitions.Investigator;

public class InvestigatorResources
{
    public int ClueTokens { get; set; }
    public int Money { get; set; }
}

public record InvestigatorResourcesDefinition(int ClueTokens, int Money);