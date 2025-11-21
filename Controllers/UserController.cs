using Depitest.Interfaces;
using Depitest.Model;
using Depitest.Repository;
using DevOne.Security.Cryptography.BCrypt;
using E_CommerceAPI.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Depitest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        IRepository<User> _userRepository;

        public UserController(IRepository<User> categoryRepository)
        {
            _userRepository = categoryRepository;
        }

        [HttpGet]
        public ActionResult GetAll()
        {
            List<User> User = _userRepository.Get();
            return Ok(User);
        }

        [HttpGet("{id:int}")]
        public ActionResult GetById(int id)
        {
            User user = _userRepository.GetById(id);
            return Ok(user);
        }

        [HttpGet("{UserName:alpha}")]
        public ActionResult GetByName(string UserName)
        {
            User user = _userRepository.GetByName(UserName);
            return Ok(user);
        }

        [HttpPost]
        public ActionResult Add(User _user)
        {
            _userRepository.Add(_user);
            return Created($"/api/User/{_user.Id}", _user);
        }

        [HttpDelete]
        public ActionResult Delete(int id)
        {
            _userRepository.Delete(id);
            return NoContent();
        }

        [HttpPut]
        public ActionResult Update(User user)
        {
            _userRepository.Update(user);
            return NoContent();
        }

        [HttpPost("Check")]
        public ActionResult CheckUser([FromBody] User loginUser)
        {
            Console.WriteLine($"Checking user: {loginUser.UserName}");
            User user = _userRepository.GetByName(loginUser.UserName);

            if (user == null)
            {
                Console.WriteLine("❌ User not found in database");
                return NotFound();
            }

            Console.WriteLine($"✅ Found user: {user.UserName}");
            Console.WriteLine($"Entered password: {loginUser.Password}");
            Console.WriteLine($"Stored hash: {user.Password}");

            bool isValid = BCryptHelper.CheckPassword(loginUser.Password, user.Password);
            Console.WriteLine($"Password valid? {isValid}");

            if (isValid)
            {
                return Ok(user);
            }
            else
            {
                return NotFound();
            }
        }
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterDto dto)
        {
            // Convert Base64 back to bytes
            var bytes = Convert.FromBase64String(dto.PhotoBase64);

            string filePath = Path.Combine("Uploads", Guid.NewGuid() + ".jpg");
            System.IO.File.WriteAllBytes(filePath, bytes);

            return Ok(new
            {
                Message = "User registered",
                SavedFile = filePath
            });
        }




    }
}
