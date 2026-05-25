using LibraryServer.Services;
using LibraryServer.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace LibraryServer.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService authService = new AuthService();

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequestDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new LoginResponseDto
                {
                    Success = false,
                    Message = "Запит не може бути порожнім.",
                    Role = null
                });
            }

            if (string.IsNullOrWhiteSpace(dto.Role) ||
                string.IsNullOrWhiteSpace(dto.Username) ||
                string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest(new LoginResponseDto
                {
                    Success = false,
                    Message = "Роль, логін і пароль є обов'язковими.",
                    Role = dto.Role
                });
            }

            string tableName;

            if (dto.Role == "Admin")
            {
                tableName = "Admins";
            }
            else if (dto.Role == "Librarian")
            {
                tableName = "Librarians";
            }
            else
            {
                return BadRequest(new LoginResponseDto
                {
                    Success = false,
                    Message = "Невідома роль користувача.",
                    Role = dto.Role
                });
            }

            bool isValidUser = authService.ValidateUser(
                tableName,
                dto.Username,
                dto.Password);

            if (!isValidUser)
            {
                return Unauthorized(new LoginResponseDto
                {
                    Success = false,
                    Message = "Неправильний логін або пароль.",
                    Role = dto.Role
                });
            }

            return Ok(new LoginResponseDto
            {
                Success = true,
                Message = "Вхід успішний.",
                Role = dto.Role
            });
        }
    }
}