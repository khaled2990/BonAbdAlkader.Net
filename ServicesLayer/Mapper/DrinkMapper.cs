using AutoMapper;
using DomainLayer.Entity;
using ServicesLayer.Dto.Drink;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Mapper
{
    public class DrinkMapper:Profile
    {
        public DrinkMapper() { 
        CreateMap<Drink,DrinkDto>().ReverseMap();
        CreateMap<Drink,CreateDrink>().ReverseMap();
        }
    }
}
