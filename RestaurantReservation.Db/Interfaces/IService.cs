namespace RestaurantReservation.Db.Interfaces;

public interface IService<TEntity>
{
  Task CreateAsync(TEntity entity);
  Task<TEntity?> GetByIdAsync(Guid id);
  Task<IEnumerable<TEntity>> GetAllAsync();
  Task UpdateAsync(TEntity entity);
  Task DeleteAsync(Guid id);
}