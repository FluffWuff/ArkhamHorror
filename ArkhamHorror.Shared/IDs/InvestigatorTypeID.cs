namespace ArkhamHorror.Shared.IDs;

//Type of character
public readonly record struct InvestigatorTypeId(string Value);

//Actual PlayerID who plays the game
public readonly record struct InvestigatorId(Guid Value);

public readonly record struct ItemTypeID(string Value);
