namespace Domain.Abstractions

{
    // Email repository abstractions
    public interface IEmailRepository<TEntity> where TEntity : class
    {
        Task<TEntity?> GetByEmailAsync(string email);
        Task<bool> ExistsWithEmailAsync(string email);
    }
}