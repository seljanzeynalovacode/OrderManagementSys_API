using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagmentSys.BLL.DTOs;

namespace OrderManagmentSys.UI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public UsersController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // 1. QEYDİYYAT (UserRegisterDto istifadə olunur)
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var user = new IdentityUser
            {
                UserName = dto.Username,
                Email = dto.Email
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (result.Succeeded)
            {
                return Ok(new { Message = "Qeydiyyat uğurla tamamlandı!" });
            }

            return BadRequest(result.Errors);
        }

        // 2. SİSTEMƏ GİRİŞ (UserLoginDto istifadə olunur)
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _signInManager.PasswordSignInAsync(dto.Username, dto.Password, isPersistent: false, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                return Ok(new { Message = "Sistemə giriş uğurludur!" });
            }

            return BadRequest(new { Message = "İstifadəçi adı və ya şifrə yanlışdır." });
        }

        // 3. İSTİFADƏÇİLƏRİN SİYAHISI (Təhlükəsiz UserDto qaytarır)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // IdentityUser siyahısını bazadan çəkirik
            var users = await _userManager.Users.ToListAsync();

            // IdentityUser-i təhlükəsiz olan UserDto-ya çeviririk (Mappyalama)
            var userDtos = users.Select(u => new UserDto
            {
                Id = Guid.Parse(u.Id), // Identity daxildə string saxlayır, Bizim BaseDto isə Guid-dir
                Username = u.UserName,
                Email = u.Email
            }).ToList();

            return Ok(userDtos);
        }

        // 4. TƏK BİR İSTİFADƏÇİNİN ALINMASI (UserDto qaytarır)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null) return NotFound(new { Message = "İstifadəçi tapılmadı." });

            var userDto = new UserDto
            {
                Id = Guid.Parse(user.Id),
                Username = user.UserName,
                Email = user.Email
            };

            return Ok(userDto);
        }
    }
}
