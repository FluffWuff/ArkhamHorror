namespace ArkhamHorror.Shared.Definitions.Investigator;

public record InvestigatorStats(
    int Sanity,
    int Stamina,
    int Focus,
    List<SpeedSneak> SpeedSneak,
    List<FightWill> FightWill,
    List<LoreLuck> LoreLuck
);

public record SpeedSneak(int Speed, int Sneak);

public record FightWill(int Fight, int Will);

public record LoreLuck(int Lore, int Luck);