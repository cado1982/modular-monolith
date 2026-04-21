using ModularMonolith.Integration.Contracts.Models;

namespace ModularMonolith.Integration.Contracts.Services;

public interface IToolService
{
    ToolModel? GetToolByIdAsync(Guid toolId);
}