using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace Bureau3440_1
{
	public class User
	{
		public string FullName { get; set; }
		public string Login { get; set; }
		public string Email { get; set; }
		public string Password { get; set; }
		public string Role { get; set; }
	}

	public static class UserManager
	{
		private static List<User> _users = new List<User>();

		static UserManager()
		{
			// Добавляем тестового администратора
			_users.Add(new User
			{
				FullName = "Администратор",
				Login = "admin",
				Email = "admin@bureau3440.ru",
				Password = "admin123",
				Role = "Администратор"
			});

			// Добавляем тестового менеджера
			_users.Add(new User
			{
				FullName = "Степанов О.А",
				Login = "manager",
				Email = "manager@bureau3440.ru",
				Password = "manager123",
				Role = "Менеджер"
			});
		}

		public static User Authenticate(string login, string password)
		{
			return _users.FirstOrDefault(u => u.Login == login && u.Password == password);
		}

		public static bool UserExists(string login)
		{
			return _users.Any(u => u.Login == login);
		}

		public static bool EmailExists(string email)
		{
			return _users.Any(u => u.Email == email);
		}

		public static void RegisterUser(User user)
		{
			_users.Add(user);
		}

		public static List<User> GetAllUsers()
		{
			return _users.ToList();
		}
	}
}
