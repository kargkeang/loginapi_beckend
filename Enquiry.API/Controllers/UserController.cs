using Enquiry.API.Model;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Enquiry.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[EnableCors("allowCors")]
	public class UserController : ControllerBase
	{
		private readonly UserDbContext _context;

		public UserController(UserDbContext context)
		{
			_context = context;
		}

		[HttpPost("CreateNewUser")]
		public IActionResult CreateUser(User obj)
		{
			var userExistWithEmail = _context.Users.SingleOrDefault(m => m.emailId == obj.emailId);
			if (userExistWithEmail == null)
			{
				obj.userId = 0;
				_context.Users.Add(obj);
				_context.SaveChanges();
				return Created("User Registered Succes", obj);
			}
			else
			{
				return StatusCode(500, "Email Id Alredy Exist");
			}
		}

		[HttpPost("Login")]
		public IActionResult Login(UserLogin obj)
		{
			var user = _context.Users.SingleOrDefault(m => m.emailId == obj.emailId && m.password == obj.password);
			if (user == null)
			{
				return StatusCode(401, "Wrong Credentials");
			}
			else
			{
				return StatusCode(200, user);
			}
		}

		[HttpGet("getUsers")]
		public IActionResult GetUsers()
		{
			var list = _context.Users.ToList();
			return Ok(list);
		}
	}
}