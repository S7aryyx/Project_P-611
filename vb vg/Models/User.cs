using System;

namespace SchoolerStudents.Models
{
    public class User
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public bool IsTeacher { get; set; }

        public User()
        {
            Login = "";
            Password = "";
            IsTeacher = false;
        }
        public User(string login, string password, bool isTeacher)
        {
            Login = login;
            Password = password;
            IsTeacher = isTeacher;
        }

        static void Auth(List<User> all_users)
        {
            Console.WriteLine("Введите логин: ");
            string input_login = Console.ReadLine();
            
            Console.WriteLine("Введите пароль: ");
            string input_password = Console.ReadLine();
            
            foreach (User user in all_users)
            {
                if (user.Login == input_login && user.Password == input_password)
                {
                    Console.WriteLine("Вы успешно вошли в систему!");
                    Console.WriteLine($"Добро пожаловать, {user.Login}!");
                    if (user.IsTeacher)
                        Console.WriteLine("Вы вошли как УЧИТЕЛЬ.");
                    else
                        Console.WriteLine("Вы вошли как УЧЕНИК.");
                }
                else
                {
                    Console.WriteLine("Такой учетной записи не существует. Попробуйте снова.");
                }
            }

        }
    }
}
