using MarketplaceAPI.Models.DTO;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace MarketplaceAPI.Controllers
{
    [RoutePrefix("api/auth")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class AuthController : ApiController
    {
        [HttpPost, Route("register")]
        public IHttpActionResult Register([FromBody] RegisterDto dto)
        {
            try
            {
                var user = Core.Core.Register(dto.Login, dto.Password, dto.ConfirmPassword);
                return Ok(new UserResponseDto
                {
                    Id = user.Id,
                    Login = user.Login,
                    Role = user.Roles.RoleName,
                    Token = user.Id.ToString()
                });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpPost, Route("login")]
        public IHttpActionResult Login([FromBody] LoginDto dto)
        {
            try
            {
                var user = Core.Core.Login(dto.Login, dto.Password);
                return Ok(new UserResponseDto
                {
                    Id = user.Id,
                    Login = user.Login,
                    Role = user.Roles.RoleName,
                    Token = user.Id.ToString()
                });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }
    }
}