using TaxiApi.Models;
using TaxiApi.Utils;

namespace TaxiApi.Services
{
    public class UserService
    {
        private readonly ApplicationDbContext _db;
        private readonly IHttpContextAccessor _contextAccessor;

        public UserService(IHttpContextAccessor contextAccessor, ApplicationDbContext db)
        {
            _contextAccessor = contextAccessor;
            _db = db;
        }
        public void UpdateLocation(User user,string location)
        {
            user.Location = location;
            _db.Update(user);
            _db.SaveChanges();
        }
        public User GetByEmail(string email)
        {
            return _db.Users.FirstOrDefault(u => u.Email == email);
        }
        public User GetById(Guid id)
        {
            return _db.Users.FirstOrDefault(u => u.Id == id);
        }
        public bool DeleteById(Guid id)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return false;
            _db.Users.Remove(user);
            _db.SaveChanges();
            return true;
        }
        public IReadOnlyCollection<User> GetAllUsers()
        {
            return _db.Users.ToList();
        }
        public User Register(string email, string password, string name, bool isDriver)
        {
            // Проверка на существующего пользователя
            var isUserExist = _db.Users.Any(u => u.Email == email);
            if (isUserExist)
            {
                throw new Exception("Пользователь существует");
            }

            // Хэш пароля
            var passwordHash = PasswordHelper.HashPassword(password);

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = email,
                PasswordHash = passwordHash,
                FullName = name,
                Role = isDriver ? UserRole.Driver : UserRole.Client
            };

            _db.Users.Add(user);
            _db.SaveChanges();
            return user;
        }
        public User RegisterAdmin(string email, string password, string name)
        {
            // Проверка на существующего пользователя
            var isUserExist = _db.Users.Any(u => u.Email == email);
            if (isUserExist)
            {
                throw new Exception("Пользователь существует");
            }

            // Хэш пароля
            var passwordHash = PasswordHelper.HashPassword(password);

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = email,
                PasswordHash = passwordHash,
                FullName = name,
                Role = UserRole.Admin
            };

            _db.Users.Add(user);
            _db.SaveChanges();
            return user;
        }
    }
}
