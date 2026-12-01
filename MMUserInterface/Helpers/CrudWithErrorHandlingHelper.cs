using System.Runtime.CompilerServices;

namespace MMUserInterface.Helpers;

public class CrudWithErrorHandlingHelper(
    ISnackbar snackbar,
    IErrorCommandHandler errorCommandHandler,
    ILogger<CrudWithErrorHandlingHelper> logger) : ICrudWithErrorHandlingHelper
{
    public async Task<bool> ExecuteWithErrorHandling(
        Func<Task> action,
        string successMessage,
        string errorMessage,
        [CallerMemberName] string operation = "")
    {
        try
        {
            throw new Exception("Test exception for error handling");

            await action();
            snackbar.Add(successMessage, Severity.Success);
            return true;
        }
        catch (Exception ex)
        {
            // 1. Log first, so it is recorded even if step 2 fails
            logger.LogError(ex, "Operation {Operation} failed: {ErrorMessage}", operation, errorMessage);

            // 2. Your existing database error log, guarded so it can't mask the original error
            try
            {
                await errorCommandHandler.CreateErrorAsync(ex);
            }
            catch (Exception loggingEx)
            {
                logger.LogError(loggingEx, "Failed to write error record to the database");
            }

            snackbar.Add(errorMessage, Severity.Error);
            return false;
        }
    }
}