using AutoMapper;
using DomainLayer.Contract;
using DomainLayer.Entity;
using DomainLayer.ExceptionHandel;
using ServicesLayer.Abstraction;
using ServicesLayer.Dto.Drink;
using ServicesLayer.Service.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Service
{
    internal class DrinkService : IDrinkService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DrinkService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task AddDrink(CreateDrink createDrink)
        {
            var drink = _mapper.Map<Drink>(createDrink);
            await _unitOfWork.GetRepository<Drink>().Add(drink);
            await _unitOfWork.GetRepository<Drink>().SaveChangesAsync();

        }

        public async Task DeleteDrink(Guid id)
        {

            var specification = new DrinkSpecification(id);
            var drink = await _unitOfWork.GetRepository<Drink>().GetById(specification);
            if (drink is null) throw new DrinkNotFoundEception(id);
            _unitOfWork.GetRepository<Drink>().Delete(drink);
            await _unitOfWork.GetRepository<Drink>().SaveChangesAsync();

        }

        public async Task<IEnumerable<DrinkDto>> GetAllDrink()
        {
            var specification = new DrinkSpecification();
            var drink = await _unitOfWork.GetRepository<Drink>().GetAll(specification);
            var drinkDto = _mapper.Map<IEnumerable<DrinkDto>>(drink);
            return drinkDto;
        }

        public async Task<DrinkDto?> GetDrinkById(Guid id)
        {
            var specification = new DrinkSpecification(id);
            var drink=await _unitOfWork.GetRepository<Drink>().GetById(specification);
            if (drink is null) throw new DrinkNotFoundEception(id);
            var drinkDto = _mapper.Map<DrinkDto>(drink);
            return drinkDto;
        }

        public async Task UpdateDrink(DrinkDto drinkDto)
        {
            var specification = new DrinkSpecification(drinkDto.Id);
            var drink = await _unitOfWork.GetRepository<Drink>().GetById(specification);
            if (drink is null) throw new DrinkNotFoundEception(drinkDto.Id);
            drink.Name=drinkDto.Name;
            drink.Price=drinkDto.Price;
           await _unitOfWork.GetRepository<Drink>().SaveChangesAsync();
        }
    }
}
