using AutoMapper;
using BlogApp.Business.DTOs.UserDTOs;
using BlogApp.Business.Helpers.Exceptions.User;
using BlogApp.Business.Services.Interfaces;
using BlogApp.Core.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Business.Services.Abstracts
{
    public class UserService : IUserService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;

        public UserService(UserManager<AppUser> userManager, IMapper mapper)
        {
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task Register(RegisterDto registerDto)
        {
            if(await _userManager.FindByEmailAsync(registerDto.Email) != null)
            {
                throw new UserException(409, "User already exists");
            }
            var user= _mapper.Map<AppUser>(registerDto);
            var result = await _userManager.CreateAsync(user,registerDto.Password);
            if (!result.Succeeded)
            {
                StringBuilder sb = new StringBuilder();
                foreach(var error in result.Errors)
                {
                    sb.Append(error.Description + " ");
                }
                throw new UserException(400, sb.ToString());
            }
        }
    }
}
