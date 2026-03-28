using EmployeeMVCPro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace EmployeeMVCPro.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IConfiguration _config;

        public EmployeeController(IConfiguration config)
        {
            _config = config;
        }

        //Index Action Method to display all Employees
        public IActionResult Index()
        {
            return View(GetEmployees());
        }
        public IActionResult Search()
        {
            return View();
        }

        //Search Action Method to search Employee by UserName and Password
        [HttpPost]
        public IActionResult Search(string UserName, string Password)
        {
            List<Employee> list = new();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("con"));

            SqlCommand cmd = new SqlCommand(@"
                SELECT e.* FROM dbo.Employees e
                INNER JOIN dbo.Users u ON e.UserName = u.UserName
                WHERE u.UserName=@username AND u.Password=@password", con);

            cmd.Parameters.AddWithValue("@username", UserName);
            cmd.Parameters.AddWithValue("@password", Password);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new Employee
                {
                    EmpId = Convert.ToInt32(dr["EmpId"]),
                    EmpName = Convert.ToString(dr["EmpName"]) ?? string.Empty,
                    Age = Convert.ToInt32(dr["Age"]),
                    Gender = Convert.ToString(dr["Gender"])?? string.Empty,
                    Salary = Convert.ToInt32(dr["Salary"]),
                    Department = dr["Department"].ToString() ?? string.Empty
                });
            }

            if (list.Count == 0)
                TempData["msg"] = "No Employee Found";

            return View("Index", list);
        }
        //Edit Action Method to display Employee details in Edit form
        public IActionResult Edit(int id)
        {
            Employee emp = new();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("con"));

            SqlCommand cmd =
                new SqlCommand("SELECT * FROM dbo.Employees WHERE EmpId=@id", con);

            cmd.Parameters.AddWithValue("@id", id);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                emp.EmpId = Convert.ToInt32(dr["EmpId"]);
                emp.EmpName = Convert.ToString(dr["EmpName"])?? string.Empty;
                emp.Age = Convert.ToInt32(dr["Age"]);
                emp.Gender = Convert.ToString(dr["Gender"]) ?? string.Empty;
                emp.Salary = Convert.ToInt32(dr["Salary"]);
                emp.Department = Convert.ToString(dr["Department"])?? string.Empty;
            }

            return View(emp);
        }
        //Edit Action Method to update Employee details in database
        [HttpPost]
        public IActionResult Edit(Employee e)
        {
            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("con"));
            
            SqlCommand cmd = new SqlCommand(@"
                UPDATE dbo.Employees 
                SET EmpName=@name, Age=@age,Gender=@gender, Salary=@salary, Department=@dept
                WHERE EmpId=@id", con);

            cmd.Parameters.AddWithValue("@name", e.EmpName);
            cmd.Parameters.AddWithValue("@age", e.Age);
            cmd.Parameters.AddWithValue("@gender", e.Gender);
            cmd.Parameters.AddWithValue("@salary", e.Salary);
            cmd.Parameters.AddWithValue("@dept", e.Department);
            cmd.Parameters.AddWithValue("@id", e.EmpId);

            con.Open();
            cmd.ExecuteNonQuery();

            TempData["msg"] = "Employee Updated Successfully";

            return RedirectToAction("Index");
        }
        //Delete Action Method to delete Employee from database
        public IActionResult Delete(int id)
        {
            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("con"));

            con.Open();

            using SqlTransaction tran = con.BeginTransaction();

            try
            {
                SqlCommand getUserCmd = new SqlCommand(
                    "SELECT UserName FROM dbo.Employees WHERE EmpId = @EmpId",
                    con, tran);

                getUserCmd.Parameters.AddWithValue("@EmpId", id);

                object? userObj = getUserCmd.ExecuteScalar();

                if (userObj != null)
                {
                    string userName = userObj.ToString()!;

                    SqlCommand deleteUserCmd = new SqlCommand(
                        "DELETE FROM dbo.Users WHERE UserName = @UserName",
                        con, tran);

                    deleteUserCmd.Parameters.AddWithValue("@UserName", userName);
                    deleteUserCmd.ExecuteNonQuery();
                }

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }

            return RedirectToAction("Index");
        }
        public IActionResult DeleteAll()
        {
            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("con"));

            SqlCommand cmd =
                new SqlCommand("DELETE FROM dbo.Employees", con);

            con.Open();
            cmd.ExecuteNonQuery();

            TempData["msg"] = "All Employees Deleted Successfully";

            return RedirectToAction("Index");
        }
        private List<Employee> GetEmployees()
        {
            List<Employee> list = new();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("con"));

            SqlCommand cmd =
                new SqlCommand("SELECT * FROM dbo.Employees", con);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new Employee
                {
                    EmpId = Convert.ToInt32(dr["EmpId"]),
                    EmpName = Convert.ToString(dr["EmpName"])?? string.Empty,
                    Age = Convert.ToInt32(dr["Age"]),
                    Gender = Convert.ToString(dr["Gender"])?? string.Empty,  
                    Salary = Convert.ToInt32(dr["Salary"]),
                    Department = Convert.ToString(dr["Department"])?? string.Empty
                });
            }

            return list;
        }
    }
}