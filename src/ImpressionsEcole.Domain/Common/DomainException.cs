namespace ImpressionsEcole.Domain.Common;

/// <summary>Règle métier violée : renvoyée au client en 400.</summary>
public sealed class DomainException(string message) : Exception(message);
