using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using TaxiApi.Models;
using static System.Net.WebRequestMethods;

namespace TaxiApi.Services
{
    public class AuthentificationService
    {
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly ApplicationDbContext _db;

        public AuthentificationService(IHttpContextAccessor contextAccessor, ApplicationDbContext db)
        {
            _contextAccessor = contextAccessor;
            _db = db;
        }

        public User? GetCurrentUser()
        {
            var userId = _contextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier)
                         ?? _contextAccessor.HttpContext?.User?.FindFirstValue(JwtRegisteredClaimNames.Sub);

            var authHeader = _contextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
                return null;

            var token = authHeader.Replace("Bearer ", "").Trim();

            // Проверяем, не в черном списке ли токен
            var isRevoked = _db.RevokedTokens.Any(t => t.Token == token);
            if (isRevoked) return null;
            if (Guid.TryParse(userId, out var userIdParsed))
            {
                return _db.Users.FirstOrDefault(u => u.Id == userIdParsed);
            }

            return null;
        }
        public void SignOut()
        {
            var user = GetCurrentUser();
            var authHeader = _contextAccessor.HttpContext?.Request?.Headers["Authorization"].ToString();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
                throw new Exception("Token not found");

            var token = authHeader.Replace("Bearer ", "").Trim();
            //get token
            _db.RevokedTokens.Add(new RevokedToken()
            {
                Id = Guid.NewGuid(),
                Expiration = DateTime.UtcNow,
                Token = token,
            });
            _db.SaveChanges();
        }
    }
}
