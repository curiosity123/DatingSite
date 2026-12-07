using System;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using DatingSite_API.Data;
using DatingSite_API.Dtos;
using DatingSite_API.Helpers;
using DatingSite_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace DatingSite_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _repository;
        private readonly IConfiguration _config;
        private readonly DataContext _context;

        private const string RefreshCookieName = "refreshToken";
        private const string RefreshCookiePath = "/api/auth";

        public AuthController(IAuthRepository repository, IConfiguration config, DataContext context)
        {
            _config = config;
            _repository = repository;
            _context = context;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register(UserForRegisterDto userForRegisterDto)
        {
            userForRegisterDto.UserName = userForRegisterDto.UserName.ToLower();

            if (await _repository.UserExists(userForRegisterDto.UserName))
                return BadRequest("Użytkownik o takiej nazwie już istnieje");

            var userToCreate = userForRegisterDto.ToUser();
            var createdUser = await _repository.Register(userToCreate, userForRegisterDto.Password);
            var userToReturn = createdUser.ToDetailsDto();


            return CreatedAtRoute("GetUser",  new {controller = "Users", id =createdUser.Id},userToReturn);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserForLoginDto userForLoginDto)
        {
            var userFromRepo = await _repository.Login(userForLoginDto.UserName.ToLower(), userForLoginDto.Password);

            if (userFromRepo == null)
                return Unauthorized();

            var now = DateTime.UtcNow;
            var refreshToken = CreateRefreshToken();
            var refreshTokenExpiresAt = now.AddDays(_config.GetValue<int>("AppSettings:RefreshTokenLifetimeDays", 30));
            _context.RefreshTokens.Add(new RefreshToken
            {
                UserId = userFromRepo.Id,
                FamilyId = Guid.NewGuid(),
                TokenHash = HashRefreshToken(refreshToken),
                CreatedAt = now,
                ExpiresAt = refreshTokenExpiresAt
            });
            await _context.SaveChangesAsync();
            SetRefreshCookie(refreshToken, refreshTokenExpiresAt);

            UserForDetailsDto user = userFromRepo.ToDetailsDto();

            return Ok(new { token = CreateAccessToken(userFromRepo), user });
        }

        [AllowAnonymous]
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            if (!Request.Cookies.TryGetValue(RefreshCookieName, out var refreshToken) || string.IsNullOrWhiteSpace(refreshToken))
            {
                ClearRefreshCookie();
                return Unauthorized();
            }

            var now = DateTime.UtcNow;
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var tokenHash = HashRefreshToken(refreshToken);
            var storedToken = await _context.RefreshTokens.SingleOrDefaultAsync(token => token.TokenHash == tokenHash);

            if (storedToken == null)
            {
                await transaction.RollbackAsync();
                ClearRefreshCookie();
                return Unauthorized();
            }

            if (storedToken.RevokedAt.HasValue)
            {
                await RevokeTokenFamily(storedToken.FamilyId, now);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                ClearRefreshCookie();
                return Unauthorized();
            }

            if (storedToken.ExpiresAt <= now)
            {
                await RevokeTokenFamily(storedToken.FamilyId, now);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                ClearRefreshCookie();
                return Unauthorized();
            }

            var user = await _context.Users.SingleOrDefaultAsync(candidate => candidate.Id == storedToken.UserId);
            if (user == null)
            {
                await RevokeTokenFamily(storedToken.FamilyId, now);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                ClearRefreshCookie();
                return Unauthorized();
            }

            var nextRefreshToken = CreateRefreshToken();
            var nextRefreshTokenHash = HashRefreshToken(nextRefreshToken);
            storedToken.RevokedAt = now;
            storedToken.ReplacedByTokenHash = nextRefreshTokenHash;
            _context.RefreshTokens.Add(new RefreshToken
            {
                UserId = storedToken.UserId,
                FamilyId = storedToken.FamilyId,
                TokenHash = nextRefreshTokenHash,
                CreatedAt = now,
                ExpiresAt = storedToken.ExpiresAt
            });

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            SetRefreshCookie(nextRefreshToken, storedToken.ExpiresAt);

            return Ok(new { token = CreateAccessToken(user) });
        }

        [AllowAnonymous]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            if (Request.Cookies.TryGetValue(RefreshCookieName, out var refreshToken) && !string.IsNullOrWhiteSpace(refreshToken))
            {
                var tokenHash = HashRefreshToken(refreshToken);
                var storedToken = await _context.RefreshTokens.SingleOrDefaultAsync(token => token.TokenHash == tokenHash);
                if (storedToken != null)
                {
                    await RevokeTokenFamily(storedToken.FamilyId, DateTime.UtcNow);
                    await _context.SaveChangesAsync();
                }
            }

            ClearRefreshCookie();
            return NoContent();
        }

        private string CreateAccessToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName)
            };
            var tokenValue = _config["AppSettings:Token"];
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenValue));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);
            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(_config.GetValue<int>("AppSettings:TokenLifetimeHours", 6)),
                SigningCredentials = credentials
            };

            var handler = new JwtSecurityTokenHandler();
            return handler.WriteToken(handler.CreateToken(descriptor));
        }

        private static string CreateRefreshToken()
        {
            return Convert.ToHexString(RandomNumberGenerator.GetBytes(64));
        }

        private static string HashRefreshToken(string refreshToken)
        {
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));
        }

        private async Task RevokeTokenFamily(Guid familyId, DateTime now)
        {
            var activeTokens = await _context.RefreshTokens
                .Where(token => token.FamilyId == familyId && token.RevokedAt == null)
                .ToListAsync();
            foreach (var token in activeTokens)
                token.RevokedAt = now;
        }

        private void SetRefreshCookie(string refreshToken, DateTime expiresAt)
        {
            Response.Cookies.Append(RefreshCookieName, refreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Strict,
                Path = RefreshCookiePath,
                Expires = expiresAt,
                IsEssential = true
            });
        }

        private void ClearRefreshCookie()
        {
            Response.Cookies.Delete(RefreshCookieName, new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Strict,
                Path = RefreshCookiePath
            });

        }
    }
}