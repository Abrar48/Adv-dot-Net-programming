using AutoMapper;
using BLL.DTOs;
using DAL.EF.Tables;
using DAL.Repos;
using System.Collections.Generic;

namespace BLL.Services
{
    public class BookingsService
    {
        BookingsRepo repo;
        Mapper mapper;

        public BookingsService(BookingsRepo repo)
        {
            this.repo = repo;
            mapper = MapperConfig.GetMapper();
        }

        public List<BookingDTO> Get()
        {
            var data = repo.Get();
            return mapper.Map<List<BookingDTO>>(data);
        }

        public BookingDTO Get(int id)
        {
            var data = repo.Get(id);
            return mapper.Map<BookingDTO>(data);
        }

        public bool Create(BookingDTO b)
        {
            var data = mapper.Map<Booking>(b);
            return repo.Create(data);
        }

        public bool Update(BookingDTO b)
        {
            var data = mapper.Map<Booking>(b);
            return repo.Update(data);
        }

        public bool Delete(int id)
        {
            return repo.Delete(id);
        }
    }
}