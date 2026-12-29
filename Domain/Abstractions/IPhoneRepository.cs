namespace Domain.Abstractions

{
    // Phone repository abstractions
    public interface IPhoneRepository<TEntity> where TEntity : class
    {
        Task<TEntity?> GetByPhoneAsync(string phone);
        Task<bool> ExistsWithPhoneAsync(string phone);
    }
}