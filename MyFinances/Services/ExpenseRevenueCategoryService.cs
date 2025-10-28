using AutoMapper;
using MyFinances.Data;
using MyFinances.DTO;
using MyFinances.Exceptions;
using MyFinances.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinances.Services
{
    public class ExpenseRevenueCategoryService
    {
        private IMapper _mapper;
        private IUnitOfWork _repositories;

        public ExpenseRevenueCategoryService(IMapper mapper, IUnitOfWork repositories)
        {
            _mapper = mapper;
            _repositories = repositories;
        }

        public List<ExpenseRevenueCategoryDTO> GetAll()
        {
            return _mapper.Map<List<ExpenseRevenueCategoryDTO>>(_repositories.CategoryRespository.GetAll());
        }

        public ExpenseRevenueCategoryDTO GetById(int id)
        {
            return _mapper.Map<ExpenseRevenueCategoryDTO>(_repositories.CategoryRespository.FindById(id));
        }

        public ExpenseRevenueCategoryDTO AddCategory(ExpenseRevenueCategoryDTO addData)
        {
            var result = _repositories.CategoryRespository.Add(_mapper.Map<ExpenseRevenueCategory>(addData));
            if (!_repositories.SaveChanges()) throw new UnableToSaveDataException();
            return _mapper.Map<ExpenseRevenueCategoryDTO>(result);
        }

        public ExpenseRevenueCategoryDTO UpdateCategory(ExpenseRevenueCategoryDTO updateData)
        {
            if (updateData.Id == null) throw new EntityNotFoundException("Category");
            var result = _repositories.CategoryRespository.UpdateOne(_mapper.Map<ExpenseRevenueCategory>(updateData), (int)updateData.Id);
            if (!_repositories.SaveChanges()) throw new UnableToSaveDataException();
            return _mapper.Map<ExpenseRevenueCategoryDTO>(result);
        }

        public void DeleteCategory(int id)
        {
            _repositories.CategoryRespository.DeleteCategory(id);
            if (!_repositories.SaveChanges()) throw new UnableToSaveDataException();
        }
    }
}
