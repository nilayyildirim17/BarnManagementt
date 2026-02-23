using Data.Context;
using Data.Repositories.Interfaces;
using Entities.Models;

namespace Data.Repositories.Concrete;

public class SoldAnimalRepository : GenericRepository<SoldAnimal>, ISoldAnimalRepository
{
    public SoldAnimalRepository(AppDbContext context) : base(context)
    {
    }
}