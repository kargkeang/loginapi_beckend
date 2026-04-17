using Enquiry.API.Model;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization; 
using Microsoft.IdentityModel.Tokens;    
using System.IdentityModel.Tokens.Jwt;  
using System.Security.Claims;            
using System.Text;                      

namespace Enquiry.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[EnableCors("allowCors")]
	public class UserController : ControllerBase
	{
		private readonly UserDbContext _context;
		private readonly IConfiguration _config; 

	
		public UserController(UserDbContext context, IConfiguration config)
		{
			_context = context;
			_config = config;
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
				// --- เริ่มกระบวนการสร้าง JWT Token ---
				var tokenHandler = new JwtSecurityTokenHandler();
				var key = Encoding.ASCII.GetBytes(_config["Jwt:Key"]); // ดึง Key จาก appsettings.json

				var tokenDescriptor = new SecurityTokenDescriptor
				{
					Subject = new ClaimsIdentity(new[]
					{
						new Claim("userId", user.userId.ToString()),
						new Claim(ClaimTypes.Email, user.emailId),
						new Claim(ClaimTypes.Name, user.fullName ?? "")
					}),
					Expires = DateTime.UtcNow.AddDays(1), // Token มีอายุ 1 วัน
					Issuer = _config["Jwt:Issuer"],
					Audience = _config["Jwt:Audience"],
					SigningCredentials = new SigningCredentials(
						new SymmetricSecurityKey(key),
						SecurityAlgorithms.HmacSha256Signature)
				};

				var token = tokenHandler.CreateToken(tokenDescriptor);
				var tokenString = tokenHandler.WriteToken(token);

				// ส่งค่ากลับไปให้ Angular (รวมทั้ง Token และข้อมูล User)
				return Ok(new
				{
					token = tokenString,
					user = user
				});
			}
		}

		[Authorize] // เพื่อล็อก API นี้ให้เข้าได้เฉพาะคนที่มี Token
		[HttpGet("getUsers")]
		public IActionResult GetUsers()
		{
			var list = _context.Users.ToList();
			return Ok(list);
		}
	}
}