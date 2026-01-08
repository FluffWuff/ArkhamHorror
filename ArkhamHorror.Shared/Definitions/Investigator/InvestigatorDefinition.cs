using ArkhamHorror.Shared.IDs;

namespace ArkhamHorror.Shared.Definitions.Investigator;

public class InvestigatorDefinition
{
    public InvestigatorTypeId InvestigatorTypeId { get; init; }
    public InvestigatorStats InvestigatorStats { get; } = new(0, 0, 0, 
        new List<SpeedSneak>(),  new List<FightWill>(), new List<LoreLuck>());

    public InvestigatorResourcesDefinition InvestigatorResourcesDefinition { get;  } = new(0, 0);
    public string Name { get; init; } = string.Empty;
    
    //TODO Add Starting Items
    //TODO Add Investigator Ability
}