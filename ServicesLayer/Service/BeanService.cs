using ServicesLayer.Abstraction;
using DomainLayer.Contract;
using DomainLayer.Entity;
using ServicesLayer.Service.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServicesLayer.Dto.Bean;
using AutoMapper;
using DomainLayer.ExceptionHandel;

namespace ServicesLayer.Service
{
    internal class BeanService : IBeanService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BeanService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task AddBean(CreateBean createBean)
        {
            //var bean=new BeanType { Name = createBean.Name };
            var bean=_mapper.Map<BeanType>(createBean);
            await _unitOfWork.GetRepository<BeanType>().Add(bean);
            await _unitOfWork.GetRepository<BeanType>().SaveChangesAsync();
        }

        public async Task DeleteBean(Guid id)
        {
            var beanspecificaion = new BeanSpecification(id);
            var bean=await _unitOfWork.GetRepository<BeanType>().GetById(beanspecificaion);
            if (bean is null) throw new BeanNotFoundEception(id);
            _unitOfWork.GetRepository<BeanType>().Delete(bean); 
           await _unitOfWork.GetRepository<BeanType>().SaveChangesAsync(); 

        }

        public async Task<IEnumerable<BeanDto>> GetAllBean()
        {
            var beanspecificaion = new BeanSpecification();
            var beans=await _unitOfWork.GetRepository<BeanType>().GetAll(beanspecificaion);
            //List<BeanDto> beanDto = [];
            //foreach (var item in beans)
            //{
            //    beanDto.Add(new BeanDto { Id = item.Id, Name = item.Name });
            //}
            //return  beanDto;
            return _mapper.Map<IEnumerable<BeanDto>>(beans);
        }

        public async Task<BeanDto> GetBeanById(Guid id)
        {
            var beanspecificaion = new BeanSpecification(id);
            var bean = await _unitOfWork.GetRepository<BeanType>().GetById(beanspecificaion);
            if (bean is null) throw new BeanNotFoundEception(id);
            //return new BeanDto { Id = bean.Id, Name = bean.Name };
            return _mapper.Map<BeanDto>(bean);
        }

        public async Task UpdateBean(BeanDto beanDto)
        {
            var beanspecificaion = new BeanSpecification(beanDto.Id);
            var bean = await _unitOfWork.GetRepository<BeanType>().GetById(beanspecificaion);
            if (bean is null) throw new BeanNotFoundEception(beanDto.Id);
            bean.Name = beanDto.Name;
            await _unitOfWork.GetRepository<BeanType>().SaveChangesAsync();
        }
    }
}
