using SchoolerStudents.Models;
using System;
using System.Text.RegularExpressions;

User CurrentUser = new User();

List<Students> students = InitialStudents(new List<Students>());
List<Teacher> teachers = InitialTeachers(new List<Teacher>());
List<User> users = InitialUsers(new List<User>());

static void Main()
{
    //// Что будет уметь ПРЕПОД ?
    //    1.Проставлять оценки ученикам
    //    2.Добавлять учеников в группу
    //    3.Удалять учеников из группы (Отчислять)
    //    4.Изменять список своих предметов
    //    5.Изменить данные о ученике
    //    6.Изменять данные о себе
        
    //    7.Просмотреть всех учеников в своей группе
    //    8.Посмотреть сводку по средним баллам своих учеников
    //    9.Посмотреть оценки по Ученику , либо по N предмету у всей группы.
        
    //// Что будет уметь УЧЕНИК ?
    //    1.Посмотреть свои оценки (с выводом по предметам).
    //    2.Посмотреть средний балл по всем предметам \ по предмету
    //    3.Посмотреть список группы и преподавателей


    //ДЗ : Исправить под текущий вариант ИНИЦИАЛИЗАЦИЮ данных для
    //1.Студентов
    //2.Преподов
    //3.Для групп
    //4.Для пользователей(Ученики + Преподы)

    //5.Вызвать и проверить АВТОРИЗАЦИЮ(Auth) для всех пользователей.
    //6.Дописать до рабочего состояния регистрацию(Register) для всех пользователей.
    //(Я +\- описал , что там нужно сделать в комментариях)
    //При регистрации учтите , что аккаунты не должны повторяться по Логину. (Проверка на уникальность)



}


static List<User> Register(List<User> users , List<Group> groups)
{
    Console.WriteLine("-=== Добро пожаловать в РЕГИСТРАЦИЮ ===-");

    Console.WriteLine("Выберите роль пользователя:(0 - Учитель, 1 - Ученик) ");
    int user_role_choice = int.Parse(Console.ReadLine());

    //Уточняем Логин
    //Утоняем Пароль
    //Уточняем ФИО

    //Проверяем выбор роли , и в зависимости от неё , начинаем регистрацию
    Teacher teacher = new Teacher();
    Students new_student = new Students();

    //Если была уточнена группа , то создаём ученика с ней , если нет , то создаём ученика без группы
    users.Add(teacher);
    users.Add(new_student);

    return users;
}

static List<Students> InitialStudents(List<Students> students)
{
    Students s1 = new Students("Артур", "Набиуллин", "Евгеньевич", DateTime.Parse("23.06.2010"), true);
    Students s2 = new Students("Рената", "Мухутдинова", "Ришатовна", DateTime.Parse("21.04.2010"), false);
    students.Add(s1);
    students.Add(s2);

    return students;
}

static List<Teacher> InitialTeachers(List<Teacher> teachers)
{
    List<string> academs_01 = new List<string>() { "Физика", "Информатика" };
    List<string> academs_02 = new List<string>() { "Алгебра", "Геометрия" };
    Teacher t1 = new Teacher(0, "Лариса", "Ароновна", "Никонова", academs_01);
    Teacher t2 = new Teacher(1, "Камиль", "Марсович", "Галиев", academs_02);
    teachers.Add(t1);
    teachers.Add(t2);

    return teachers;
}

static List<User> InitialUsers(List<User> users)
{
    User u1 = new User(0, "1111", "1111", true);
    User u2 = new User(1, "7777", "7777", false);
    User u3 = new User(2, "4444", "4444", false);
    users.Add(u1);
    users.Add(u2);
    users.Add(u3);
    return users;
}