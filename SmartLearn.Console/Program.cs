using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

class Program
{
    // ================= SESSION STATE =================
    static bool isLoggedIn = false;
    static string currentUser = "";
    static string currentRole = "";

    // ================= USER STORAGE =================
    static Dictionary<string, string> passwords = new();
    static Dictionary<string, string> emails = new();
    static Dictionary<string, string> roles = new();

    // ================= COURSE DATA =================
    static string[] courses =
    {
        "Data Science",
        "Machine Learning",
        "Artificial Intelligence",
        "Web Development",
        "Mobile App Development",
        "Cloud Computing",
        "Cyber Security",
        "Big Data Analytics",
        "Python Programming",
        "Digital Marketing"
    };

    static void Main()
    {
        Console.WriteLine("Welcome to SmartLearn Console Application!");

        while (true)
        {
            Console.Clear();

            if (!isLoggedIn)
            {
                ShowAuthMenu();
            }
            else
            {
                switch (currentRole)
                {
                    case "Student":
                        ShowStudentDashboard();
                        break;
                    case "Instructor":
                        ShowInstructorDashboard();
                        break;
                    case "Admin":
                        ShowAdminDashboard();
                        break;
                }
            }
        }
    }

    // ================= AUTH MENU =================
    static void ShowAuthMenu()
    {
        Console.WriteLine("1. Login");
        Console.WriteLine("2. Register");
        Console.WriteLine("3. Exit");
        Console.Write("Choice: ");

        switch (Console.ReadLine())
        {
            case "1":
                Login();
                break;
            case "2":
                RegisterUser();
                break;
            case "3":
                Environment.Exit(0);
                break;
            default:
                InvalidOption();
                break;
        }
    }

    // ================= REGISTRATION =================
    static void RegisterUser()
    {
        Console.Clear();
        Console.Write("Username: ");
        string username = Console.ReadLine()!;

        if (!ValidateUsername(username) || passwords.ContainsKey(username))
        {
            Console.WriteLine("Invalid or duplicate username.");
            Pause();
            return;
        }

        Console.Write("Password: ");
        string password = Console.ReadLine()!;
        if (!ValidatePassword(password))
        {
            Console.WriteLine("Invalid password.");
            Pause();
            return;
        }

        Console.Write("Email: ");
        string email = Console.ReadLine()!;
        if (!ValidateEmail(email))
        {
            Console.WriteLine("Invalid email.");
            Pause();
            return;
        }

        Console.Write("Role (Student / Instructor / Admin): ");
        string role = Console.ReadLine()!;
        if (role != "Student" && role != "Instructor" && role != "Admin")
        {
            Console.WriteLine("Invalid role.");
            Pause();
            return;
        }

        passwords[username] = password;
        emails[username] = email;
        roles[username] = role;

        Console.WriteLine("Registration successful!");
        Pause();
    }

    // ================= LOGIN =================
    static void Login()
    {
        Console.Clear();
        Console.Write("Username: ");
        string username = Console.ReadLine()!;

        if (!passwords.ContainsKey(username))
        {
            Console.WriteLine("User not found.");
            Pause();
            return;
        }

        Console.Write("Password: ");
        string password = Console.ReadLine()!;

        if (passwords[username] != password)
        {
            Console.WriteLine("Incorrect password.");
            Pause();
            return;
        }

        isLoggedIn = true;
        currentUser = username;
        currentRole = roles[username];

        Console.WriteLine($"Welcome {username} ({currentRole})!");
        Pause();
    }

    // ================= STUDENT DASHBOARD =================
    static void ShowStudentDashboard()
    {
        Console.Clear();
        Console.WriteLine("Student Dashboard");
        Console.WriteLine("1. Browse Courses");
        Console.WriteLine("2. My Courses");
        Console.WriteLine("3. Progress");
        Console.WriteLine("4. Take Quiz");
        Console.WriteLine("5. Logout");

        switch (Console.ReadLine())
        {
            case "1":
                BrowseCourses();
                break;
            case "5":
                Logout();
                break;
            default:
                ComingSoon();
                break;
        }
    }

    // ================= INSTRUCTOR DASHBOARD =================
    static void ShowInstructorDashboard()
    {
        Console.Clear();
        Console.WriteLine("Instructor Dashboard");
        Console.WriteLine("1. My Courses");
        Console.WriteLine("2. Create Course");
        Console.WriteLine("3. View Students");
        Console.WriteLine("4. Grade");
        Console.WriteLine("5. Logout");

        switch (Console.ReadLine())
        {
            case "5":
                Logout();
                break;
            default:
                ComingSoon();
                break;
        }
    }

    // ================= ADMIN DASHBOARD =================
    static void ShowAdminDashboard()
    {
        Console.Clear();
        Console.WriteLine("Admin Dashboard");
        Console.WriteLine("1. Manage Users");
        Console.WriteLine("2. Manage Courses");
        Console.WriteLine("3. Reports");
        Console.WriteLine("4. Settings");
        Console.WriteLine("5. Logout");

        switch (Console.ReadLine())
        {
            case "5":
                Logout();
                break;
            default:
                ComingSoon();
                break;
        }
    }

    // ================= COURSE BROWSING =================
    static void BrowseCourses()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("1. View All Courses");
            Console.WriteLine("2. Search Courses");
            Console.WriteLine("3. Back");

            switch (Console.ReadLine())
            {
                case "1":
                    DisplayAllCourses();
                    break;
                case "2":
                    SearchCourses();
                    break;
                case "3":
                    return;
                default:
                    InvalidOption();
                    break;
            }
        }
    }

    static void DisplayAllCourses()
    {
        Console.Clear();
        for (int i = 0; i < courses.Length; i++)
            Console.WriteLine($"{i + 1}. {courses[i]}");

        Pause();
    }

    static void SearchCourses()
    {
        Console.Clear();
        Console.Write("Keyword: ");
        string keyword = Console.ReadLine()!.ToLower();

        bool found = false;

        foreach (string course in courses)
        {
            if (course.ToLower().Contains(keyword))
            {
                Console.WriteLine(course);
                found = true;
            }
        }

        if (!found)
            Console.WriteLine("No results found.");

        Pause();
    }

    // ================= LOGOUT =================
    static void Logout()
    {
        isLoggedIn = false;
        currentUser = "";
        currentRole = "";

        Console.WriteLine("Logged out successfully.");
        Pause();
    }

    // ================= VALIDATION =================
    static bool ValidateUsername(string username) =>
        username.Length >= 4;

    static bool ValidatePassword(string password) =>
        password.Length >= 6;

    static bool ValidateEmail(string email) =>
        Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    // ================= HELPERS =================
    static void Pause()
    {
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    static void ComingSoon()
    {
        Console.WriteLine("Feature coming in Week 2.");
        Pause();
    }

    static void InvalidOption()
    {
        Console.WriteLine("Invalid option.");
        Pause();
    }
}
