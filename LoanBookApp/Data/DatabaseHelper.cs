using System.Data;
using System.Configuration;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace MicroFinanceApp.Data
{
    public class DatabaseHelper
    {
        private readonly string connectionString;

        public DatabaseHelper()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            connectionString = config.GetConnectionString("MicroFinanceDB");
        }

        public int AddCustomer(string customerName, string firstName, string lastName, string nic, string address, string area, string phone1, string phone2, string email)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("AddCustomer", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CustomerName", customerName);
                cmd.Parameters.AddWithValue("@FirstName", firstName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@LastName", lastName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@NIC", nic);
                cmd.Parameters.AddWithValue("@Address", address ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Area", area ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PhoneNumber1", phone1);
                cmd.Parameters.AddWithValue("@PhoneNumber2", phone2 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", email ?? (object)DBNull.Value);

                conn.Open();
                int newId = Convert.ToInt32(cmd.ExecuteScalar());
                return newId;
            }
        }

        public int AddLoanWithInstallments(int customerId, decimal amount, DateTime startDate, int nOfinstallments, decimal installemntAmount, decimal insterestRate, string loanType)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("AddLoanWithInstallments", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@LoanAmount", amount);
                cmd.Parameters.AddWithValue("@LoanDate", startDate);
                cmd.Parameters.AddWithValue("@Installments", nOfinstallments);
                cmd.Parameters.AddWithValue("@InstallmentAmount", installemntAmount);
                cmd.Parameters.AddWithValue("@InterestRate", insterestRate);
                cmd.Parameters.AddWithValue("@LoanType", loanType);
                conn.Open();

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void MarkInstallmentAsPaid(int collectionId, decimal collectedAmount, string collectedBy, DateOnly collectedDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("MarkInstallmentAsPaid", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CollectionId", collectionId);
                cmd.Parameters.AddWithValue("@CollectedAmount", collectedAmount);
                cmd.Parameters.AddWithValue("@CollectedDate", collectedDate);
                cmd.Parameters.AddWithValue("@CollectedBy", collectedBy);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public void MarkInstallmentAsUnpaid(int collectionId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("MarkInstallmentAsUnPaid", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CollectionId", collectionId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void MarkInstallmentAsNotPaid(int collectionId, bool isChecked)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("MarkInstallmentAsNotPaid", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CollectionId", collectionId);
                cmd.Parameters.AddWithValue("@IsChecked", isChecked);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetAllCustomers()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("[dbo].[GetAllCustomers]", conn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetLoansByCustomer(int customerId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("[dbo].[GetLoansByCustomer]", conn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                da.SelectCommand.Parameters.AddWithValue("@CustomerId", customerId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetInstallmentsByLoan(int loanId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("[dbo].[GetLoanInstallments]", conn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                da.SelectCommand.Parameters.AddWithValue("@LoanId", loanId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void DeleteCustomer(int customerId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("DeleteCustomer", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteLoan(int loanId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("DeleteLoan", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LoanId", loanId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetReportData(string filter, DateOnly startDate, DateOnly endDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("[dbo].[GetReportData]", conn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                da.SelectCommand.Parameters.AddWithValue("@Filter", filter);
                da.SelectCommand.Parameters.AddWithValue("@StartDate", startDate);
                da.SelectCommand.Parameters.AddWithValue("@EndDate", endDate);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetExcelReportData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("[dbo].[GetExcelReportData]", conn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetDailyLoanDetails(DateOnly date)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("[dbo].[GetDailyLoanDetails]", conn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                da.SelectCommand.Parameters.AddWithValue("@Date", date);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
