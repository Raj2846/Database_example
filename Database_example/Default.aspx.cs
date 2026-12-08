using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace EmployeeTrackApp
{
    public partial class _Default : Page
    {
        // server only: used to create the database
        string serverOnly = "server=localhost;uid=root;port=3309;pwd=";

        // server + database: used for everything else
        string connectionString = "server=localhost;uid=root;port=3309;pwd=;database=employeedb";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // create the database and table, then show any existing records
                if (CreateDatabaseAndTable())
                {
                    ShowData();
                }
            }
        }

        // Creates the database and the table if they do not exist yet.
        // Returns true if everything is ready, false if there was a problem.
        bool CreateDatabaseAndTable()
        {
            try
            {
                // 1. create the database
                using (MySqlConnection con = new MySqlConnection(serverOnly))
                {
                    con.Open();
                    MySqlCommand cmd = new MySqlCommand("CREATE DATABASE IF NOT EXISTS employeedb", con);
                    cmd.ExecuteNonQuery();
                }

                // 2. create the table inside it
                string createQuery = @"CREATE TABLE IF NOT EXISTS employees
                                       (
                                           EmpId INT PRIMARY KEY,
                                           Name VARCHAR(50) NOT NULL,
                                           Department VARCHAR(30),
                                           Designation VARCHAR(30),
                                           Salary DECIMAL(10,2),
                                           JoiningDate DATE
                                       )";

                using (MySqlConnection con2 = new MySqlConnection(connectionString))
                {
                    con2.Open();
                    MySqlCommand cmd2 = new MySqlCommand(createQuery, con2);
                    cmd2.ExecuteNonQuery();
                }

                return true;
            }
            catch (MySqlException ex)
            {
                lblMsg.Text = "Cannot connect to database: " + ex.Message;
                return false;
            }
        }

        // Shows the records in the grid, in the selected sort order.
        void ShowData()
        {
            try
            {
                // the sort value comes from the fixed dropdown list, not from typed text
                string showQuery = "SELECT EmpId, Name, Department, Designation, Salary, " +
                                   "DATE_FORMAT(JoiningDate, '%d-%m-%Y') AS Joined " +
                                   "FROM employees ORDER BY " + ddlSort.SelectedValue;

                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();
                    MySqlDataAdapter adapter = new MySqlDataAdapter(showQuery, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    gvEmp.DataSource = dt;
                    gvEmp.DataBind();
                }
            }
            catch (MySqlException ex)
            {
                lblMsg.Text = "Cannot connect to database: " + ex.Message;
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            if (txtId.Text.Trim() == "" || txtName.Text.Trim() == "" || txtDept.Text.Trim() == "" ||
                txtDesig.Text.Trim() == "" || txtSalary.Text.Trim() == "" || txtDate.Text.Trim() == "")
            {
                lblMsg.Text = "Please fill all fields.";
                return;
            }

            try
            {
                string insertQuery = @"INSERT INTO employees VALUES (@id, @name, @dept, @desig, @salary, @date)";

                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();
                    MySqlCommand cmd = new MySqlCommand(insertQuery, con);
                    cmd.Parameters.AddWithValue("@id", txtId.Text);
                    cmd.Parameters.AddWithValue("@name", txtName.Text);
                    cmd.Parameters.AddWithValue("@dept", txtDept.Text);
                    cmd.Parameters.AddWithValue("@desig", txtDesig.Text);
                    cmd.Parameters.AddWithValue("@salary", txtSalary.Text);
                    cmd.Parameters.AddWithValue("@date", txtDate.Text);
                    cmd.ExecuteNonQuery();
                }

                lblMsg.Text = "Employee inserted successfully";
                ShowData();
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                    lblMsg.Text = "Employee ID already exists.";
                else
                    lblMsg.Text = "Database error: " + ex.Message;
            }
        }

        protected void btnDisplay_Click(object sender, EventArgs e)
        {
            gvEmp.PageIndex = 0;
            ShowData();
            lblMsg.Text = "Data is being displayed below";
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtId.Text.Trim() == "")
            {
                lblMsg.Text = "Enter the Employee ID to update.";
                return;
            }

            try
            {
                string updateQuery = @"UPDATE employees SET Designation=@desig, Salary=@salary WHERE EmpId=@id";

                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();
                    MySqlCommand cmd = new MySqlCommand(updateQuery, con);
                    cmd.Parameters.AddWithValue("@id", txtId.Text);
                    cmd.Parameters.AddWithValue("@desig", txtDesig.Text);
                    cmd.Parameters.AddWithValue("@salary", txtSalary.Text);
                    int rows = cmd.ExecuteNonQuery();

                    if (rows == 0)
                        lblMsg.Text = "No employee found with this ID.";
                    else
                    {
                        lblMsg.Text = "Employee updated successfully";
                        ShowData();
                    }
                }
            }
            catch (MySqlException ex)
            {
                lblMsg.Text = "Database error: " + ex.Message;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtId.Text.Trim() == "")
            {
                lblMsg.Text = "Enter the Employee ID to delete.";
                return;
            }

            try
            {
                string deleteQuery = @"DELETE FROM employees WHERE EmpId = @id";

                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();
                    MySqlCommand cmd = new MySqlCommand(deleteQuery, con);
                    cmd.Parameters.AddWithValue("@id", txtId.Text);
                    int rows = cmd.ExecuteNonQuery();

                    if (rows == 0)
                        lblMsg.Text = "No employee found with this ID.";
                    else
                    {
                        lblMsg.Text = "Employee deleted successfully";
                        gvEmp.PageIndex = 0;
                        ShowData();
                    }
                }
            }
            catch (MySqlException ex)
            {
                lblMsg.Text = "Database error: " + ex.Message;
            }
        }

        // SORTING: runs when the user picks a different option in the dropdown
        protected void ddlSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvEmp.PageIndex = 0;
            ShowData();
        }

        // PAGING: runs when the user clicks a page number
        protected void gvEmp_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvEmp.PageIndex = e.NewPageIndex;
            ShowData();
        }
    }
}