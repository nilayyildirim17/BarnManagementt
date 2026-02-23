using Data.Context;
using Data.Repositories.Interfaces;
using Entities.Models;

namespace Data.Repositories.Concrete;

public class SoldProductRepository : GenericRepository<SoldProduct>, ISoldProductRepository
{
    public SoldProductRepository(AppDbContext context) : base(context)
    {
    }
}