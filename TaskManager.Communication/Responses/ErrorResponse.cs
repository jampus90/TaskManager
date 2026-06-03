namespace TaskManager.Communication.Responses;

public class ErrorResponse
{
    public List<string> Errors { get; set; }

    public ErrorResponse(string error) => Errors = new List<string> { error };

    public ErrorResponse(List<string> errors) => Errors = errors;
}
