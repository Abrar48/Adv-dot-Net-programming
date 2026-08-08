using AutoMapper;
using BLL.DTOs;
using DAL.EF.Tables;
using DAL.Repos;
using System.Collections.Generic;

namespace BLL.Services
{
    public class WorkspacesService
    {
        WorkspacesRepo repo;
        Mapper mapper;

        public WorkspacesService(WorkspacesRepo repo)
        {
            this.repo = repo;
            mapper = MapperConfig.GetMapper();
        }

        public List<WorkspaceDTO> Get()
        {
            var data = repo.Get();
            return mapper.Map<List<WorkspaceDTO>>(data);
        }

        public WorkspaceDTO Get(int id)
        {
            var data = repo.Get(id);
            return mapper.Map<WorkspaceDTO>(data);
        }

        public bool Create(WorkspaceDTO w)
        {
            var data = mapper.Map<Workspace>(w);
            return repo.Create(data);
        }

        public bool Update(WorkspaceDTO w)
        {
            var data = mapper.Map<Workspace>(w);
            return repo.Update(data);
        }

        public bool Delete(int id)
        {
            return repo.Delete(id);
        }
    }
}