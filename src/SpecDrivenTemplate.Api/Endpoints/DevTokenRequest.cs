namespace SpecDrivenTemplate.Api.Endpoints;

public sealed record DevTokenRequest(string User, string[] Roles);
