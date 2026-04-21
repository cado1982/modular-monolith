using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ModularMonolith.Integration.Api.Requests;
using ModularMonolith.Integration.Contracts.Services;

namespace ModularMonolith.Integration.Api.Endpoints;

internal static class GetToolByIdEndpoint
{
    internal static IEndpointRouteBuilder Map(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/integration/tools/{id:guid}", Handle);
        return routes;
    }

    private static IResult Handle([AsParameters] GetToolByIdRequest request, IToolService toolService)
    {
        var tool = toolService.GetToolByIdAsync(request.Id);
        return tool is null ? Results.NotFound() : Results.Ok(tool);
    }
}
