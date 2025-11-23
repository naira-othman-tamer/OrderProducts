
namespace OrderProducts.Repository
{
    public class GeneralRepository<T> where T : BaseModel
    {
        private readonly Context _context;
        private readonly DbSet<T> _dbSet;

        public GeneralRepository(Context Context )
        {
            _context = Context;
            _dbSet = _context.Set<T>();
        }

        public IQueryable<T> GetAll()
        {
            IQueryable<T>? query = _dbSet.Where(x => !x.IsDeleted);
            return query;
        }

        public async Task<T> GetById(int id)
        {
            T? value = await _dbSet.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            return value;
        }

        public async Task<T> GetByIdWithTracking(int id)
        {
            T? item = await _dbSet.AsTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            return item;       
        }

        public async Task Add(T entity) 
        {
           await _dbSet.AddAsync(entity);
           await _context.SaveChangesAsync();
        }

        public async Task Update(T entity) 
        {
          //  T item = await GetByIdWithTracking(entity.Id);
             _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task SoftDeleteById(int id) 
        {
            T entity = await GetByIdWithTracking(id);
            entity.IsDeleted = true;
            await _context.SaveChangesAsync();
        }
    }
}
