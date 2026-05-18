using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms.DataVisualization.Charting;


namespace LivingCostManagement
{
    public partial class Form1: Form
    {
        string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=LivingCostDB;Trusted_Connection=True;";

        public class Transaction
        {
            public string Type { get; set; }
            public string Name { get; set; }
            public decimal Amount { get; set; }

        }

        List<Transaction> list = new List<Transaction>();

        public Form1()
        {
            InitializeComponent();
        }


        private void LoadData()
        {
            dgvData.Rows.Clear();

            using (SqlConnection con= new SqlConnection(connectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("SELECT * FROM Transactions",con);
                SqlDataReader reader = cmd.ExecuteReader();

                while(reader.Read())
                {
                    dgvData.Rows.Add(
                        reader["Id"],
                        reader["Type"].ToString(),
                        reader["Name"].ToString(),
                        reader["Amount"].ToString(),
                        reader["TransactionDate"]==DBNull.Value
                        ? ""
                        :Convert.ToDateTime(reader["TransactionDate"]).ToString("yyyy-MM-dd"),
                        reader["Category"].ToString()
                    );

                }

            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {

            decimal amount;

            if (!decimal.TryParse(txtAmount.Text, out amount))
            {
                MessageBox.Show("Invalid amount");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Transactions(Type,Name,Amount,TransactionDate,Category) VALUES (@Type,@Name,@Amount,@Date,@Category)", con);

                cmd.Parameters.AddWithValue("@Type", cmbType.Text);
                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@Date", dtpDate.Value.Date);
                cmd.Parameters.AddWithValue("@Category", cmbCategory.Text);

                cmd.ExecuteNonQuery();

            }

            MessageBox.Show("Saved to database!");

            LoadData();
            txtName.Clear();
            txtAmount.Clear();

        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            decimal income = 0;
            decimal expense = 0;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("SELECT Type,Amount FROM Transactions", con);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string type = reader["Type"].ToString();
                    decimal amount = Convert.ToDecimal(reader["Amount"]);

                    if (type == "Income")
                        income += amount;
                    else
                        expense += amount;
                }

                decimal balance = income - expense;

                MessageBox.Show(
                    "Income: " + income +
                    "\nExpense: " + expense +
                    "\nBalance: " + balance

                    );
            }

        }            

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbType.Items.Add("Income");
            cmbType.Items.Add("Expense");
            cmbType.SelectedIndex = 0;

            dgvData.Columns.Clear();

            dgvData.Columns.Add("Id", "Id");
            dgvData.Columns.Add("Type", "Type");
            dgvData.Columns.Add("Name", "Name");
            dgvData.Columns.Add("Amount", "Amount");
            dgvData.Columns.Add("TransactionDate", "Date");
            dgvData.Columns.Add("Category", "Category");

            dgvData.Columns["Id"].Visible = false;

            cmbCategory.Items.Add("Food");
            cmbCategory.Items.Add("Rent");
            cmbCategory.Items.Add("Transport");
            cmbCategory.Items.Add("Shopping");
            cmbCategory.Items.Add("Travel");
            cmbCategory.Items.Add("Salary");
            cmbCategory.SelectedIndex = 0;


            LoadData();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(dgvData.SelectedRows.Count==0)
            {
                MessageBox.Show("Please select a row to delete");
                return;
            }

            //int id = dgvData.SelectedRows[0].Index + 1;

            int id = Convert.ToInt32(dgvData.SelectedRows[0].Cells["Id"].Value);

            using (SqlConnection con=new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "Delete FROM Transactions WHERE Id=@Id", con);
                cmd.Parameters.AddWithValue("@Id", id);

                cmd.ExecuteNonQuery();

            }

            MessageBox.Show("Deleted!");

            LoadData();            

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to update");
                return;
            }

            // int id = dgvData.SelectedRows[0].Index + 1;
            int id = Convert.ToInt32(dgvData.SelectedRows[0].Cells["Id"].Value);

            decimal amount;

            if (!decimal.TryParse(txtAmount.Text, out amount))
            {
                MessageBox.Show("Invalid amount");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Transactions SET Type=@Type,Name=@Name,Amount=@Amount,TransactionDate=@Date,Category=@Category WHERE Id=@Id", con);

                cmd.Parameters.AddWithValue("@Type", cmbType.Text);
                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@Date", dtpDate.Value.Date
                );
                cmd.Parameters.AddWithValue("@Category", cmbCategory.Text);              



                cmd.Parameters.AddWithValue("@Id", id);

                cmd.ExecuteNonQuery();

            }

            MessageBox.Show("Updated!");

            LoadData();

        }        

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvData.Rows[e.RowIndex];

                cmbType.Text = row.Cells["Type"].Value.ToString();
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtAmount.Text = row.Cells["Amount"].Value.ToString();
                dtpDate.Value = Convert.ToDateTime(row.Cells["TransactionDate"].Value
                );
                cmbCategory.Text = row.Cells["Category"].Value.ToString();
            }

        }

        /*
         private void btnSearch_Click(object sender, EventArgs e)
          {
            if(txtSearch.Text.Trim()=="")
            {
                LoadData();
                return;

            }                          
                        
            
            dgvData.Rows.Clear();

            using(SqlConnection con=new SqlConnection(connectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Transactions WHERE Name LIKE @Name", con);

                cmd.Parameters.AddWithValue("@Name", "%" + txtSearch.Text + "%");

                SqlDataReader reader = cmd.ExecuteReader();

                while(reader.Read())
                {
                  dgvData.Rows.Add(
                        reader["Id"],
                        reader["Type"].ToString(),
                        reader["Name"].ToString(),
                        reader["Amount"].ToString()
                    );                                   
                }  
            }

        }        
        */

       /*
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

     */
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text.Trim() == "")
            {
                LoadData();
                return;

            }

            dgvData.Rows.Clear();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                /*SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Transactions WHERE Name LIKE @Name", con);
                */

                SqlCommand cmd = new SqlCommand(
                    @"SELECT * FROM Transactions
                      WHERE Type LIKE @Search
                      OR Name LIKE @Search
                      OR CAST(Amount As NVARCHAR) LIKE @Search", con);

                cmd.Parameters.AddWithValue("@Search", "%" + txtSearch.Text + "%");

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    dgvData.Rows.Add(
                          reader["Id"],
                          reader["Type"].ToString(),
                          reader["Name"].ToString(),
                          reader["Amount"].ToString()
                      );
                }
            }

        }
        private void btnMonthlyReport_Click(object sender, EventArgs e)
        {
            decimal income = 0;
            decimal expense = 0;

            using (SqlConnection con =
                new SqlConnection(connectionString))

            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    @"SELECT Type,Amount FROM Transactions
                    WHERE YEAR(TransactionDate)=@Year
                    AND MONTH(TransactionDate)=@Month", con);

                cmd.Parameters.AddWithValue(
                    "@Year", dtpMonth.Value.Year);

                cmd.Parameters.AddWithValue(
                    "@Month",
                    dtpMonth.Value.Month);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string type =
                        reader["Type"].ToString();

                    decimal amount =
                        Convert.ToDecimal(
                            reader["Amount"]);
                    if (type == "Income")
                        income += amount;
                    else
                        expense += amount;
                }

            }

            decimal balance = income - expense;

            MessageBox.Show(
                "Month: " +
                dtpMonth.Value.ToString("yyyy-MM") +
                "\n\nIncome: " + income +
                "\nExpense: " + expense +
                "\nBalance: " + balance

            );
        }

        private void btnCategoryReport_Click(object sender, EventArgs e)
        {
            string report = "";

            using(SqlConnection conn=
                new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                @"SELECT Category,SUM(Amount) As Total
                FROM Transactions
                WHERE Type='Expense'
                AND YEAR(TransactionDate)=@Year
                AND MONTH(TransactionDate)=@Month
                GROUP BY Category", conn);

                cmd.Parameters.AddWithValue(
                    "@Year", dtpMonth.Value.Year);
                cmd.Parameters.AddWithValue(
                    "@Month", dtpMonth.Value.Month);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    report +=
                        reader["Category"].ToString()
                        + ":"
                        + reader["Total"].ToString()
                        + "\n";
                }               


            }

            MessageBox.Show(
                "Category Report\n\n" + report);      


        }

        private void btnPieChart_Click(object sender, EventArgs e)
        {
            chartExpense.Series.Clear();

            Series series = new Series();
            series.ChartType = SeriesChartType.Pie;

            using(SqlConnection con=new SqlConnection(connectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(@"SELECT Category,SUM(Amount) As Total FROM Transactions
                WHERE Type='Expense'
                GROUP BY Category", con);

                SqlDataReader reader = cmd.ExecuteReader();

                while(reader.Read())
                {
                    series.Points.AddXY(
                        reader["Category"].ToString(),
                        Convert.ToDecimal(
                            reader["Total"]));
                }    
            }

            chartExpense.Series.Add(series);
        }
    }
}


