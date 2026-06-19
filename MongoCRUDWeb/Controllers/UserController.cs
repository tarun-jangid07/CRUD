using Microsoft.AspNetCore.Mvc;
using MongoCRUDWeb.Models;
using MongoCRUDWeb.Services;
using MongoDB.Driver;
using MongoCRUDWeb.DTOs;

namespace MongoCRUDWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly MongoDBService _mongoDBService;

        public UserController(MongoDBService mongoDBService)
        {
            _mongoDBService = mongoDBService;
        }

        [HttpPost]
        public IActionResult InsertUser(CreateUserDto dto)
        {
            User user = new User()
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                UserType = dto.UserType,
                DateOfBirth = dto.DateOfBirth,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
            };

            var collection = _mongoDBService.GetCollection();

            

            

            var existingEmail =
                collection.Find(x => x.Email == user.Email).FirstOrDefault();

            if (existingEmail != null)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Email already exists",
                    Data = null
                });
            }

            var existingPhone = 
                collection.Find(x => x.Phone == user.Phone).FirstOrDefault();
            if (existingPhone != null) 
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Phone number already exists",
                    Data = null
                });
            }


            collection.InsertOne(user);

            return Ok(new ApiResponse<User>
            {
                Success = true,
                Message = "User Inserted Successfully",
                Data = user
            });
        }

        [HttpGet]
        
        public IActionResult GetAllUsers()
        {
            var collection = _mongoDBService.GetCollection();

            var users = collection.Find(_ => true).ToList();

            return Ok(new ApiResponse<List<User>>
            {
                Success = true,
                Message = "User fetched successfully",
                Data = users
            });
        }

        [HttpGet("{id}")]
        public IActionResult GetUserById(string id)
        {
            var collection = _mongoDBService.GetCollection();

            var user = collection.Find(x => x.Id == id).FirstOrDefault();

            if (user == null)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "User not found",
                    Data = null
                });
            }
            return Ok(new ApiResponse<User>
            {
                Success = true,
                Message = "User fetched successfully",
                Data = user
            });
        }

        [HttpPut("{id}")]

        public IActionResult UpdateUser(string id, UpdateUserDto dto)
        {
            var collection = _mongoDBService.GetCollection();

            var user = collection.Find(X => X.Id == id).FirstOrDefault();    

            if(user == null)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "User not found",
                    Data = null
                });
            }

            var existingEmail = 
                collection.Find(x => x.Email == dto.Email && x.Id != id)
                .FirstOrDefault();

            if (existingEmail != null) 
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Email already exists",
                    Data = null
                });
            }

            var existingPhone = 
                collection.Find(x => x.Phone == dto.Phone && x.Id != id)
                .FirstOrDefault();
            if (existingPhone != null)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Phone already exists",
                    Data = null
                });
            }

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.Email = dto.Email;
            user.Phone = dto.Phone;
            user.UserType = dto.UserType;
            user.DateOfBirth = dto.DateOfBirth;

            user.UpdatedAt = DateTime.Now;

            collection.ReplaceOne(x => x.Id == id, user);

            return Ok(new ApiResponse<User>
            {
                Success = true,
                Message = "User Updated successfully",
                Data = user
            });

        }

        [HttpDelete("{id}")]

        public IActionResult DeleteUser(string id) 
        {
            var collection = _mongoDBService.GetCollection();

            var user = collection.Find(x => x.Id == id).FirstOrDefault();

            if (user == null) 
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "User not found",
                    Data = null
                });
            }

            collection.DeleteOne(x => x.Id == id);

            return Ok(new ApiResponse<string>
            {
                Success = true,
                Message = "User delet successfully",
                Data = null
            });
        }
    }
}
