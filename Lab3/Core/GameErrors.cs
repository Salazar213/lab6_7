namespace Lab3.Core;

public sealed class HeroNotFoundException(string message) : ArgumentException(message);

public sealed class HeroNameTakenException(string message) : ArgumentException(message);

public sealed class InsufficientGoldException(string message) : InvalidOperationException(message);