using MySql.Data.MySqlClient;
using System.Data;

namespace Payroll_project_1_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // ===================== ADD EMPLOYEE =====================
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con = DbConnection.GetConnection())
                {
                    con.Open();

                    string query = @"INSERT INTO employees
                    (name, department, designation, basic_salary, date_of_join)
                    VALUES (@name, @dept, @desig, @salary, @doj)";

                    MySqlCommand cmd = new MySqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@name", txtName.Text);
                    cmd.Parameters.AddWithValue("@dept", txtDept.Text);
                    cmd.Parameters.AddWithValue("@desig", txtDesig.Text);
                    cmd.Parameters.AddWithValue("@salary", Convert.ToDecimal(txtSalary.Text));
                    cmd.Parameters.AddWithValue("@doj", dtpDOJ.Value);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Employee added successfully!");
                ClearEmployeeFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding employee: " + ex.Message);
            }
        }

        private void ClearEmployeeFields()
        {
            txtName.Clear();
            txtDept.Clear();
            txtDesig.Clear();
            txtSalary.Clear();
            dtpDOJ.Value = DateTime.Now;
        }

        // ===================== ADD DEDUCTIONS =====================
        private void btnSaveDeduction_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con = DbConnection.GetConnection())
                {
                    con.Open();

                    string query = @"INSERT INTO deductions
                    (employee_id, tax, pf, insurance)
                    VALUES (@empId, @tax, @pf, @ins)";

                    MySqlCommand cmd = new MySqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@empId", Convert.ToInt32(txtEmpId.Text));
                    cmd.Parameters.AddWithValue("@tax", Convert.ToDecimal(txtTax.Text));
                    cmd.Parameters.AddWithValue("@pf", Convert.ToDecimal(txtPF.Text));
                    cmd.Parameters.AddWithValue("@ins", Convert.ToDecimal(txtInsurance.Text));

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Deductions added successfully!");
                ClearDeductionFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding deductions: " + ex.Message);
            }
        }

        private void ClearDeductionFields()
        {
            txtEmpId.Clear();
            txtTax.Clear();
            txtPF.Clear();
            txtInsurance.Clear();
        }

        private void lblDOJ_Click(object sender, EventArgs e)
        {

        }
    }
}
