using AutoMapper;
using BlogApp.Business.DTOs.CategoryDTOs;
using BlogApp.Business.Helpers.Exceptions.Base;
using BlogApp.Business.Helpers.Exceptions.Category;
using BlogApp.Business.Services.Interfaces;
using BlogApp.Core.Models;
using BlogApp.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Business.Services.Abstracts
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _rep;
        private readonly IMapper _mapper;

        public CategoryService(ICategoryRepository rep, IMapper mapper)
        {
            _rep = rep;
            _mapper = mapper;
        }

        public async Task<CreateCategoryDto> CreateAsync(CreateCategoryDto dto)
        {
            var category = _mapper.Map<Category>(dto);
            if (await _rep.IsExistsAsync(x=>x.Name==dto.Name))
            {
                throw new CategoryException(409, "This category already exist");
            }
            var addedCategory = await _rep.AddAsync(category);
            await _rep.SaveChangesAsync();
            return _mapper.Map<CreateCategoryDto>(addedCategory);
        }

        public async Task DeleteAsync(int id)
        {
            var category = await GetByIdAsync(id);
            if (category == null) throw new NotFoundException(404,"Category not found");
            _rep.Delete(_mapper.Map<Category>(category));
            await _rep.SaveChangesAsync();
        }

        public ICollection<GetCategoryDto> GetAll()
        {
            var categories = _rep.GetAll();
            return _mapper.Map<ICollection<GetCategoryDto>>(categories);
        }

        public async Task<GetCategoryDto> GetByIdAsync(int id)
        {
            if(id <= 0)
            {
                throw new NegativeOrZeroIdException(400,"Id must be greater than zero");
            }
            var category = await _rep.GetByIdAsync(id);
            if (category == null) throw new NotFoundException(404,"Category not found");

            return _mapper.Map<GetCategoryDto>(category);
        }

        public async Task SoftDeleteAsync(int id)
        {
            var category = await GetByIdAsync(id);
            if (category == null) throw new NotFoundException(404, "Category not found");
            _rep.SoftDelete(_mapper.Map<Category>(category));
            await _rep.SaveChangesAsync();
        }

        public async Task<UpdateCategoryDto> UpdateAsync(UpdateCategoryDto dto)
        {
            if (dto.Id <= 0) throw new NegativeOrZeroIdException(400,"Id must be grater than zero");
            var category = await GetByIdAsync(dto.Id);
            if (category == null) throw new NotFoundException(404, "Category not found");
            if(await _rep.IsExistsAsync(x => x.Name == dto.Name))
            {
                throw new CategoryException(409, "Category already exist");
            }
            _rep.Update(_mapper.Map<Category>(dto));
            await _rep.SaveChangesAsync();
            var updatedCategory = await GetByIdAsync(dto.Id);
            return _mapper.Map<UpdateCategoryDto>(updatedCategory);
        }
    }
}
