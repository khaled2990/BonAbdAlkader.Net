


using ServicesLayer.Dto.Bean;

namespace ServicesLayer.Abstraction
{
    public interface IBeanService
    {
        Task<IEnumerable<BeanDto>> GetAllBean();
        Task<BeanDto> GetBeanById(Guid id);
        Task DeleteBean(Guid id);
        Task UpdateBean(BeanDto beanDto);
        Task AddBean(CreateBean createBean);
    }
}
