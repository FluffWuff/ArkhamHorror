using ArkhamHorror.Shared.Definitions.Investigator;
using ArkhamHorror.Shared.IDs;

namespace ArkhamHorror.Shared.State;

public class InvestigatorState
{
    public InvestigatorId InvestigatorId { get; }
    public InvestigatorTypeId InvestigatorTypeId { get; }
    
    public InvestigatorStats BaseStats { get; }
    public InvestigatorStats EffectiveStats { get; set; }
    
    public InvestigatorResources Resources { get; set; } 
    
    public string Name { get; init; } = string.Empty;
    public int CurrentSanity { get; set; }
    public int CurrentStamina { get; set; }

    public InvestigatorState(InvestigatorId investigatorId, InvestigatorDefinition definition)
    {
        InvestigatorId = investigatorId;
        InvestigatorTypeId = definition.InvestigatorTypeId;
        
        BaseStats = definition.InvestigatorStats;
        EffectiveStats = BaseStats;

        Resources = new InvestigatorResources
        {
            ClueTokens = definition.InvestigatorResourcesDefinition.ClueTokens,
            Money = definition.InvestigatorResourcesDefinition.Money,
        };
    }
}