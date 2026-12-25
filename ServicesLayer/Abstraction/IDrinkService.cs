
using ServicesLayer.Dto.Drink;

namespace ServicesLayer.Abstraction
{
    public interface IDrinkService
    {
        public Task<IEnumerable<DrinkDto>> GetAllDrink();
        Task<DrinkDto?> GetDrinkById(Guid id);
        Task AddDrink(CreateDrink createDrink);
        Task UpdateDrink(DrinkDto drinkDto);
        Task DeleteDrink(Guid id);

    }
}
