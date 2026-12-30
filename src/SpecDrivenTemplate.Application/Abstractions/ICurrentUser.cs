namespace SpecDrivenTemplate.Application.Abstractions;

public interface ICurrentUser
{
    string? Subject { get; }
    IReadOnlyCollection<string> Roles { get; }
    bool IsInRole(string role);
}
