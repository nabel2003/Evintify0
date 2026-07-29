using Azure.Core;
using Evintify.Data;
using Evintify.DTOs;
using Evintify.Models;
using Evintify.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;


namespace Evintify.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDataContext _db;
        private readonly AuthService _auth;
        public UserController(AppDataContext db, AuthService auth)
        {
            _db = db;
            _auth = auth;
        }
        [HttpPost("register")]
        public IActionResult Register(RegisterDto data)
        {
            if (data == null) { return NotFound(); }
            if (_db.Users.Any(x => x.Email == data.Email)) { return BadRequest("name is already here "); }
            if (data.Role == Enums.Role.Admin) { return BadRequest("you cant regester as an admin"); }
            var user = new User();
            string HashedPass = _auth.Hash(data.Password);
            user.Name = data.Name;
            user.Role = data.Role;
            user.Email = data.Email;
            user.Password = HashedPass;
            _db.Users.Add(user);
            _db.SaveChanges();
            return Ok();
        }

        [HttpPost("login")]
        public IActionResult login(LoginDto data)
        {
            if (data == null) { return BadRequest(); }

            var user = _db.Users.SingleOrDefault(u => u.Email == data.Email);
            if (user == null) return Unauthorized("Invalid email or password.");



            if (!_auth.Verify(data.Password, user.Password))
            {
                return Unauthorized("Invalid email or password.");
            }

            var token = _auth.GenerateToken(user);
            return Ok(new { token });
        }
        [HttpGet("get-users")]
        [Authorize(Roles = "Admin")]
        public IActionResult getAll()
        {
            var users = new List<UserInfo>();
            foreach (var user in _db.Users)
            {
                UserInfo dto = new UserInfo();
                dto.Email = user.Email;
                dto.CreateAt = user.CreateAt;
                dto.Role = user.Role;
                dto.id = user.id;
                dto.Name = user.Name;
                users.Add(dto);
            }
            if (users.IsNullOrEmpty())
            {
                return BadRequest();
            }
            return Ok(users);
        }
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]

        public IActionResult update(int id, UpdateDataDto data)
        {
            var result = _db.Users.FirstOrDefault(x => x.id == id);
            if (result == null) return NotFound("User not found.");
            result.Email = data.Email;
            result.Password = _auth.Hash(data.Password); result.Name = data.Name;
            _db.SaveChanges();
            return Ok();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]

        public IActionResult del(int id)
        {
            var user = _db.Users.FirstOrDefault(x => x.id == id);
            if (user == null) return NotFound("User not found.");
            _db.Users.Remove(user);
            _db.SaveChanges();
            return Ok();
        }

    }
}
