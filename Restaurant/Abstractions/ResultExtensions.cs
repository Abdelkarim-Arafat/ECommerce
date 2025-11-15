namespace ECommerce.Abstractions;

public static class ResultExtensions
{
    public static ObjectResult ToProblem(this Result result)
    {
        if (result.IsSuccess)
            throw new InvalidOperationException("can not convert success result to problem");

        var problem = Results.Problem(statusCode: result.Error.statusCode);


        var problemDetails = problem.GetType()
            .GetProperty(nameof(ProblemDetails))!.GetValue(problem) as ProblemDetails;


        problemDetails!.Extensions = new Dictionary<string, Object?>
        {
            { "error" , new[] {
                result.Error
            }
            }
        };

        //var problemDetails = new ProblemDetails
        //{
        //    Type =
        //    Status = statusCode,
        //    Title = title,
        //    Extensions = new Dictionary<string, Object?>
        //    {
        //        { "error" , new[] { result.Error } }
        //    }
        //};
        return new ObjectResult(problemDetails);
    }
}
