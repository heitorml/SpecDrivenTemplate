namespace SpecDrivenTemplate.Application.Abstractions;

/// <summary>
/// Confirma a transação. É aqui que os eventos de domínio viram linhas da Outbox,
/// na MESMA transação do agregado — nunca publicar no broker antes de salvar.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
