using ModularMonolith.Integration.Contracts.Models;
using ModularMonolith.Integration.Contracts.Services;

namespace ModularMonolith.Integration.Application.Services;

internal sealed class ToolService : IToolService
{
    public ToolModel? GetToolByIdAsync(Guid toolId)
    {
        return new ToolModel
        {
            ToolId = toolId
        };
    }
}