using Data.Context;
using Data.Repositories.Interfaces;
using Entities.Models;

namespace Data.Repositories.Concrete;

public class AnimalTypeRepository : GenericRepository<AnimalType>, IAnimalTypeRepository
{
    public AnimalTypeRepository(AppDbContext context) : base(context)
    {
    }
}