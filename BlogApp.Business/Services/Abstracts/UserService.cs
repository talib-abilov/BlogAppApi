using AutoMapper;
using BlogApp.Business.DTOs.UserDTOs;
using BlogApp.Business.Helpers.Exceptions.User;
using BlogApp.Business.Services.Interfaces;
using BlogApp.Core.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Business.Services.Abstracts
{
    public class UserService : IUserService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;

        public UserService(UserManager<AppUser> userManager, IMapper mapper, IConfiguration config)
        {
            _userManager = userManager;
            _mapper = mapper;
            _config = config;
        }

        public async Task<string> Login(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.EmailOrUsername) ?? await _userManager.FindByNameAsync(dto.EmailOrUsername);
            if (user == null)
            {
                throw new UserException(400, "Email or password is not correct");
            }
            var result = await _userManager.CheckPasswordAsync(user, dto.Password);
            if(!result) throw new UserException(400, "Email or password is not correct");

            var _claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id),
                new Claim(ClaimTypes.Name,user.Name),
                new Claim(ClaimTypes.Email,user.Email)
            };

            SecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:SecurityKey"]));

            SigningCredentials credentials = new SigningCredentials( key,SecurityAlgorithms.HmacSha256);

            JwtSecurityToken token = new JwtSecurityToken(
               issuer: _config["JWT:Issuer"],
               audience: _config["JWT:Audience"],
               claims: _claims ,
               signingCredentials: credentials,
               expires: DateTime.UtcNow.AddMinutes(60)

                );
            var handler = new JwtSecurityTokenHandler().WriteToken(token);
            return handler;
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
