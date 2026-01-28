namespace Anfx.Profuturo.Sofom.Application.Common.Saga;


public class SagaOrchestrator<TContext>
{
    private readonly List<ISagaStep<TContext>> _steps = new();

    public SagaOrchestrator<TContext> AddStep(ISagaStep<TContext> step)
    {
        _steps.Add(step);
        return this;
    }

    public async Task<Result> ExecuteAsync(TContext context)
    {
        var executedSteps = new Stack<ISagaStep<TContext>>();

        foreach (var step in _steps)
        {
            var result = await step.ExecuteAsync(context);
            if (!result.IsSuccess)
            {
                // rollback en orden inverso
                while (executedSteps.Count > 0)
                {
                    var prevStep = executedSteps.Pop();
                    await prevStep.CompensateAsync(context);
                }
                return result;
            }
            executedSteps.Push(step);
        }

        return Result.Success();
    }
}
