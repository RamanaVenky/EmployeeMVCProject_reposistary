using EmployeeMVCPro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace EmployeeMVCPro.Controllers
{
    public class AccountController : Controller
    {
        private readonly IConfiguration _config;

        public AccountController(IConfiguration config)
        {
            _config = config;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Login l)
        {
            if (!ModelState.IsValid)
                return View(l);

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("con"));

            SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Users WHERE UserName=@username AND Password=@password", con);

            cmd.Parameters.AddWithValue("@username", l.UserName);
            cmd.Parameters.AddWithValue("@password", l.Password);

            con.Open();
            int count = (int)cmd.ExecuteScalar();

            if (count == 1)
                return RedirectToAction("Index", "Employee");

            ViewBag.msg = "Invalid Username or Password";
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Employee e)
        {
            if (!ModelState.IsValid)
                return View(e);

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("con"));

            SqlCommand cmd = new SqlCommand(@"
                INSERT INTO dbo.Users(UserName,Password)
                VALUES(@username,@password);

                INSERT INTO dbo.Employees(EmpName,Age,Gender,Salary,Department,UserName)
                VALUES(@name,@age,@gender,@salary,@dept,@username)", con);

            cmd.Parameters.AddWithValue("@username", e.UserName);
            cmd.Parameters.AddWithValue("@password", e.Password);
            cmd.Parameters.AddWithValue("@name", e.EmpName);
            cmd.Parameters.AddWithValue("@age", e.Age);
            cmd.Parameters.AddWithValue("@gender", e.Gender);
            cmd.Parameters.AddWithValue("@salary", e.Salary);
            cmd.Parameters.AddWithValue("@dept", e.Department);

            con.Open();
            cmd.ExecuteNonQuery();

            TempData["msg"] = "Employee Inserted Successfully";

            return RedirectToAction("Index", "Employee");
        }
    }
}