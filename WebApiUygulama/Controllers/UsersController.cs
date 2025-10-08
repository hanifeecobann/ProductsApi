using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApiUygulama.DTO;
using WebApiUygulama.Models;

namespace WebApiUygulama.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    //info@gokhanyuksel.com password:12345
    public class UsersController : ControllerBase
    {

        private UserManager<Appuser> _userManager;
        private readonly SignInManager<Appuser> _signInManager;
        private readonly IConfiguration _configuration;
        public UsersController(UserManager<Appuser> userManager, SignInManager<Appuser> signInManager, IConfiguration configuration)
        {

            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;//Key bilgisini development kısmından almak için inject edildi
        }

        [HttpPost("register")]
        public async Task<IActionResult> CreateUser(UserDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var user = new Appuser
            {
                UserName = model.UserName,
                Email = model.Email,
                FullName = model.FullName,
                DateAdded = DateTime.Now
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                return StatusCode(201);
            }

            return BadRequest(result.Errors);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                return BadRequest(new { message = "Email Hatalı" });
            }
            var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);//false kilitlenme için

            if (result.Succeeded)
            {
                return Ok(new { token = GenerateJWT(user) });
            }
            return Unauthorized();//403 durum kodu "Yetkisiz Erişim"
        }

        private object GenerateJWT(Appuser user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();//token oluşturucu nesnesi 
            var key = Encoding.ASCII.GetBytes(_configuration.GetSection("AppSettings:Secret").Value ?? "");//key bilgisinin value değerini BYTE OLARAK  aldık.Token’ın doğruluğunu garanti edecek gizli anahtarı byte dizisine dönüştürüyoruz.


            //SecurityTokenDescriptor :JWT’nin içeriğini ve imzasını tanımlar.Yani bu nesne: “Token’ın içinde hangi bilgiler olacak, ne kadar geçerli olacak, nasıl imzalanacak ?” sorularını cevaplar.
            var tokenDescriptor = new SecurityTokenDescriptor
            {

                Subject = new ClaimsIdentity(new Claim[]
                {
                    //kullanıcının kayıtlı Idsi
                    new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                    new Claim(ClaimTypes.Name,user.UserName ?? "")
                    //Bu iki satır token’a gömülür ve sonradan kimlik doğrulama yapılırken bu bilgiler okunur
                }),
                Expires = DateTime.UtcNow.AddDays(1),//1gün sonra süresi bitecek
                SigningCredentials = new SigningCredentials(
                                     new SymmetricSecurityKey(key),
                                     SecurityAlgorithms.HmacSha256Signature)//key'in oluşma durumu
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
