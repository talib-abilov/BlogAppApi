using BlogApp.Business.DTOs.CategoryDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Business.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<GetCategoryDto> GetByIdAsync(int id);
        ICollection<GetCategoryDto> GetAll();
        Task<CreateCategoryDto> CreateAsync(CreateCategoryDto dto);
        Task<UpdateCategoryDto> UpdateAsync(UpdateCategoryDto dto);
        Task DeleteAsync(int id);   
        Task SoftDeleteAsync(int id);
    }
}
