namespace ImpressionsEcole.Application.Common;

public sealed class NotFoundException(string message) : Exception(message);
public sealed class ForbiddenException(string message = "Action non autorisée.") : Exception(message);
public sealed class UnauthorizedException(string message = "Téléphone ou PIN incorrect.") : Exception(message);
