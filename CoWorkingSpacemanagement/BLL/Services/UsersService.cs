using AutoMapper;
using BLL.DTOs;
using DAL.EF.Tables;
using DAL.Repos;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services
{
    public class UsersService
    {
        UsersRepo repo;
        Mapper mapper;

        public UsersService(UsersRepo repo)
        {
            this.repo = repo;
            mapper = MapperConfig.GetMapper();
        }

        public bool Create(UserDTO u)
        {
            var data = mapper.Map<User>(u);

            // ensure CreatedAt and Role set
            if (data.CreatedAt == DateTime.MinValue)
                data.CreatedAt = DateTime.Now;

            if (string.IsNullOrEmpty(data.Role))
                data.Role = "User";

            return repo.Create(data);
        }

        public UserDTO GetByEmail(string email)
        {
            var obj = repo.Get().FirstOrDefault(x => x.Email == email);
            if (obj == null) return null;
            return mapper.Map<UserDTO>(obj);
        }

        public List<UserDTO> Get()
        {
            var data = repo.Get();
            return mapper.Map<List<UserDTO>>(data);
        }

        public UserDTO Get(int id)
        {
            var data = repo.Get(id);
            return mapper.Map<UserDTO>(data);
        }

        public bool Update(UserDTO u)
        {
            var data = mapper.Map<User>(u);
            return repo.Update(data);
        }

        public bool Delete(int id)
        {
            return repo.Delete(id);
        }
    }
}