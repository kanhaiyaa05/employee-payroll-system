using MySql.Data.MySqlClient;

namespace Payroll_project_1_
{
    public class DbConnection
    {
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(
    "server=localhost;user=root;password=Kaizen@11;database=employee_payroll_project;"
);

        }
    }
}
