using AutoMapper;
using OrderManagmentSys.BLL.DTOs;
using OrderManagmentSys.BLL.Services.Interfaces;
using OrderManagmentSys.DAL.Entities;
using OrderManagmentSys.DAL.Repository;

namespace OrderManagmentSys.BLL.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IGenericRepository<Product> _repository;
        private readonly IMapper _mapper;

        public ProductService(IGenericRepository<Product> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task AddAsync(ProductDto dto)
        {
            var author = _mapper.Map<Product>(dto);
            await _repository.AddAsync(author);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var authors = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<ProductDto>>(authors);
        }

        public async Task<ProductDto> GetByIdAsync(Guid id)
        {
            var author = await _repository.GetByIdAsync(id);
            return _mapper.Map<ProductDto>(author);
        }

        public async Task UpdateAsync(ProductDto dto)
        {
            var author = _mapper.Map<Product>(dto);
            await _repository.UpdateAsync(author);
        }
    }
}
