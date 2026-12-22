using DVLD.Api.Extensions;
using DVLD.Application;
using DVLD.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddApiPresentation(builder.Configuration)
    .AddJwtAuthentication()
    .AddApiRateLimiting(builder.Configuration)
    .AddSwaggerDocumentation();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors(ApiPresentationExtensions.CorsPolicyName);
app.UseSecurityAuditLogging();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapHealthChecks("/health").AllowAnonymous();
app.MapControllers();

app.Run();
