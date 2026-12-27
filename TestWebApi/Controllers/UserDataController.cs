using Microsoft.AspNetCore.Mvc;
using TestWebApi.Models;

namespace TestWebApi.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class UserDataController : ControllerBase
    {
        //Return List of Users

        //localhost:5196//api/userData/GetUsers
        [HttpGet("GetUsers")]
        public IActionResult GetUsers()
        {
            var users = new[]
            {
                new
                {
                    Id = 1,
                    FirstName = "Emily",
                    LastName = "Johnson",
                    Age = 29,
                    Gender = "Female",
                    EMail= "Emily.johnson@gmail.com",
                    City = "Pheonix",
                    Department = "Support"
                },
                new
                {
                    Id = 2,
                    FirstName = "Robert",
                    LastName = "Patinson",
                    Age = 34,
                    Gender = "Male",
                    EMail= "robert.pat@gmail.com",
                    City = "London",
                    Department = "Engineering"
                },
                new
                {
                    Id = 3,
                    FirstName = "Samuel",
                    LastName = "Ridget",
                    Age = 33,
                    Gender = "Male",
                    EMail= "Sam.radt@gmail.com",
                    City = "England",
                    Department = "Marketing"
                },
            };
            return Ok(users);
        }

        //Accepts userId and UserName from the query string
        // /api/User/GetUserdByQuery?UserId=1&UserName=Arsheed

        [HttpGet("GetUserByQuery")]
        public IActionResult GetUserByQuery([FromQuery] int UserId, string UserName)
        {
            var Users = new
            {
                Id = UserId,
                FirstName = UserName,
                LastName = "JohnSon",
                Age = 29,
                Gender = "Female",
                Phone = "+91-99887365098",
                EMail = "Emily.johnson@gmail.com",
                City = "Pheonix",
                Department = "Support",
                Role = "Admin",
                IsActive = true
            };
            // Return user details as JSON with HTTP 200 ok
            return Ok(Users);
        }

        //Accept User details from the Http request Body
        [HttpPost("CreateUser")]
        public IActionResult CreateUser([FromBody] User user)
        {
            // Check Whether user details are received
            if (user == null)
            {
                return BadRequest("Please provide user details");
            }

            //Prepare Response
            var result = new

            {
                user.Id,
                user.FirstName,
                user.LastName,
                user.Age,
                user.Gender,
                user.Email,
                user.Phone,
                user.City,
                user.Department,
                user.Role,

            };

            return StatusCode(201, result);
        }

        [HttpGet("GetUserByQuery")]
        public IActionResult GetUserByQuery1([FromQuery] int UserId, string UserName)
        {
            var Users = new
            {
                Id = UserId,
                FirstName = UserName,
                LastName = "JohnSon",
                Age = 29,
                Gender = "Female",
                Phone = "+91-99887365098",
                EMail = "Emily.johnson@gmail.com",
                City = "Pheonix",
                Department = "Support",
                Role = "Admin",
                IsActive = true
            };
            // Return user details as JSON with HTTP 200 ok
            return Ok(Users);
        }

        //Accept Api details from the Http request Header
        [HttpPost("UpdateUser/{Id}")]
        public IActionResult UpdateUser(
            [FromQuery] int UserId,
            [FromBody] User user,
            [FromHeader] string ApiKey)
        {
            // Validate Api key from request Header
            if (ApiKey != "ARSHEED123")
            {
                return Unauthorized("Invalid Api Key!!!");
            }
            //validate UserId
            if (UserId <= 0)
            {
                return BadRequest("Invalid User Id");
            }

            //Check Whether UserId matches the request body
            if (UserId != user.Id)
            {
                return BadRequest("User Id does not match");
            }

            //Prepare Updatee user details
            var result = new

            {
                user.Id,
                user.FirstName,
                user.LastName,
                user.Age,
                user.Gender,
                user.Email,
                user.Phone,
                user.City,
                user.Department,
                user.Role,

            };

            return StatusCode(201, result);

        }

        [HttpDelete("DeleteUser")]
        public IActionResult DeleteUser(
            [FromQuery] int UserId,
            [FromHeader] string ApiKey)

        {
            //Validate Api key from request Header
            if(ApiKey != "ARSHEED123")
            {
                return Unauthorized("Invalid API Key!!!");
            }

            //Validate UserId
            if(UserId <=0)
            {
                return BadRequest("Invalid Usr Id");
            }

            //Prepare delete response
            var result = new
            {
                Id = UserId,
                Message = "User Deleted Successfully"
            };

            // Returns HTTP 200 Ok
            return Ok(result);

        }

    }
}