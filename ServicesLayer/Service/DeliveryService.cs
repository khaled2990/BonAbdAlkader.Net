using AutoMapper;
using DomainLayer.Contract;
using DomainLayer.Entity;
using DomainLayer.ExceptionHandel;
using ServicesLayer.Abstraction;
using ServicesLayer.Dto.Delivery;
using ServicesLayer.Service.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Service
{
    internal class DeliveryService : IDeliveryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DeliveryService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task AddDelivery(CreateDelivery createDelivery)
        {
            //var delivery = new DeliveryMethod
            //{
            //    Price = createDelivery.Price,
            //    AreaSpace = createDelivery.AreaSpace,
            //};
            var delivery =_mapper.Map<DeliveryMethod>(createDelivery);
            await _unitOfWork.GetRepository<DeliveryMethod>().Add(delivery);
           await _unitOfWork.GetRepository<DeliveryMethod>().SaveChangesAsync();
        }

        public async Task DeleteDelivery(Guid id)
        {
            var deliverySpecification = new DeliverySpecification(id);
            var delivery = await _unitOfWork.GetRepository<DeliveryMethod>().GetById(deliverySpecification);
            if (delivery is null) throw new DeliveryNotFoundEception(id);
            _unitOfWork.GetRepository<DeliveryMethod>().Delete(delivery);
            await _unitOfWork.GetRepository<DeliveryMethod>().SaveChangesAsync();
        }

        public async Task<IEnumerable<DeliveryDto>> GetAllDelivery()
        {
            var deliverySpecification = new DeliverySpecification();
            var deliverys =await _unitOfWork.GetRepository<DeliveryMethod>().GetAll(deliverySpecification);
            //List<DeliveryDto> deliveryDtos = new List<DeliveryDto>();
            //foreach (var item in delivery)
            //{
            //    deliveryDtos.Add(new DeliveryDto { Id = item.Id, Price = item.Price,AreaSpace=item.AreaSpace });
            //}
            //return deliveryDtos;

            return _mapper.Map<IEnumerable<DeliveryDto>>(deliverys);
        }

        public async Task<DeliveryDto> GetDeliveryById(Guid id)
        {
            var deliverySpecification = new DeliverySpecification(id);
            var delivery=await _unitOfWork.GetRepository<DeliveryMethod>().GetById(deliverySpecification);
            if (delivery is null) throw new DeliveryNotFoundEception(id);
            //var deliveryDto = new DeliveryDto
            //{
            //    Id = delivery.Id,
            //    Price = delivery.Price,
            //    AreaSpace = delivery.AreaSpace,
            //};
            //return deliveryDto;

            return _mapper.Map<DeliveryDto>(delivery);

        }

        public async Task UpdateDelivery(DeliveryDto deliveryDto)
        {
            var deliverySpecification = new DeliverySpecification(deliveryDto.Id);
            var delivery = await _unitOfWork.GetRepository<DeliveryMethod>().GetById(deliverySpecification);
            if (delivery is null) throw new DeliveryNotFoundEception(deliveryDto.Id);
            delivery.Price = deliveryDto.Price;
            delivery.AreaSpace = deliveryDto.AreaSpace;
            await _unitOfWork.GetRepository<DeliveryMethod>().SaveChangesAsync();

        }
    }
}
