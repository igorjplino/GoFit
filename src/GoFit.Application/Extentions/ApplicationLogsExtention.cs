using Microsoft.Extensions.Logging;

namespace GoFit.Application.Extentions;
public static partial class ApplicationLogsExtention
{
    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Start execution of the command '{commandName}'")]
    public static partial void ExecutingCommand(
        this ILogger logger, string commandName);

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Validating command '{commandName}'")]
    public static partial void ValidatingCommand(
        this ILogger logger, string commandName);

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Command '{commandName}' is not valid for execution, total errors found: {totalErrors}")]
    public static partial void CommandIsInvalid(
        this ILogger logger, string commandName, int totalErrors);

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "Request '{requestName}' needs an actor but none could be resolved")]
    public static partial void RequestHasNoActor(
        this ILogger logger, string requestName);

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "Request '{requestName}' was forbidden: {reason}")]
    public static partial void RequestForbidden(
        this ILogger logger, string requestName, string reason);
}
