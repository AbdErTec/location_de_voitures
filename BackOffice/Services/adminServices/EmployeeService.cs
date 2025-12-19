using location_de_voiture_.net.BackOffice.DataAccess;
using location_de_voiture_.net.Shared.Models;
// using location_de_voiture_.net.
using MySql.Data.MySqlClient;
using System.Data;
using location_de_voiture_.net.BackOffice.Services.SharedServices;

namespace location_de_voiture_.net.BackOffice.Services.adminServices
{
    public static class EmployeeService
    {
        
        public static DataTable GetAllEmployees()
        {
            string query = @"
                SELECT e.EmployeeId, e.userid AS UserId, u.Email AS Email, 
                       u.FirstName AS FirstName, u.LastName AS LastName, 
                       e.hiredate AS HireDate
                FROM employees e
                INNER JOIN users u ON e.userid = u.UserId
                ORDER BY u.LastName, u.FirstName";

            return DataAccess.DataAccess.GetDataTable(query);
        }

      
        public static Employee? GetEmployeeById(int employeeId)
        {
            string query = @"
                SELECT e.EmployeeId, e.userid AS UserId, 
                       e.hiredate AS HireDate
                FROM employees e
                WHERE e.EmployeeId = @EmployeeId";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@EmployeeId", employeeId)
            };

            DataTable dt = DataAccess.DataAccess.GetDataTable(query, parameters);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new Employee
                {
                    EmployeeId = Convert.ToInt32(row["EmployeeId"]),
                    UserId = Convert.ToInt32(row["UserId"]),
                    HireDate = Convert.ToDateTime(row["HireDate"])
                };
            }

            return null;
        }

       
        public static int AddEmployee(Employee employee)
        {
            string query = @"
                INSERT INTO employees (userid, hiredate)
                VALUES (@UserId, @HireDate)";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@UserId", employee.UserId),
                new MySqlParameter("@HireDate", employee.HireDate)
            };

            return DataAccess.DataAccess.ExecuteNonQuery(query, parameters);
        }

        
        public static int UpdateEmployee(Employee employee)
        {
            string query = @"
                UPDATE employees
                SET hiredate = @HireDate
                WHERE EmployeeId = @EmployeeId";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@EmployeeId", employee.EmployeeId),
                new MySqlParameter("@HireDate", employee.HireDate)
            };

            return DataAccess.DataAccess.ExecuteNonQuery(query, parameters);
        }

       
       public static int DeleteEmployee(int employeeId)
        {
            
            Employee? emp = GetEmployeeById(employeeId);
            if (emp == null)
                return 0; 

            int userId = emp.UserId;

            string queryEmp = "DELETE FROM employees WHERE EmployeeId = @EmployeeId";
            MySqlParameter[] empParams = new MySqlParameter[]
            {
        new MySqlParameter("@EmployeeId", employeeId)
            };

            int rows = DataAccess.DataAccess.ExecuteNonQuery(queryEmp, empParams);

            if (rows > 0)
            {
               
                UserService.DeleteUser(userId);
            }

            return rows;
        }

    }
}