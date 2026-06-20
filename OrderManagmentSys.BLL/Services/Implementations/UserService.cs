using AutoMapper;
using OrderManagmentSys.BLL.DTOs;
using OrderManagmentSys.BLL.Services.Interfaces;
using OrderManagmentSys.DAL.Entities;
using OrderManagmentSys.DAL.Repository;

namespace OrderManagmentSys.BLL.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IGenericRepository<User> _repository;
        private readonly IMapper _mapper;

        public UserService(IGenericRepository<User> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task AddAsync(UserDto dto)
        {
            var book = _mapper.Map<User>(dto);
            await _repository.AddAsync(book);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var books = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<UserDto>>(books);
        }

        public async Task<UserDto> GetByIdAsync(Guid id)
        {
            var book = await _repository.GetByIdAsync(id);
            return _mapper.Map<UserDto>(book);
        }

        public async Task UpdateAsync(UserDto dto)
        {
            var book = _mapper.Map<User>(dto);
            await _repository.UpdateAsync(book);
        }
    }
}
