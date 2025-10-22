using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace e_learningPlatform
{
    public partial class Users : System.Web.UI.Page
    {
        string connString = ConfigurationManager.ConnectionStrings["DbCon"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindUsers();
            }
        }
        private void BindUsers(string search = "")
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = "SELECT userid, name, email, status, createdat FROM users";

                if (!string.IsNullOrEmpty(search))
                {
                    query += " WHERE name LIKE @search OR email LIKE @search";
                }

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (!string.IsNullOrEmpty(search))
                        cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvUsers.DataSource = dt;
                    gvUsers.DataBind();
                }
            }
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            BindUsers(txtSearch.Text.Trim());
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            int userId = Convert.ToInt32((sender as Button).CommandArgument);
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                // Delete transactions first
                SqlCommand cmd1 = new SqlCommand("DELETE FROM transactions WHERE userid=@id", conn);
                cmd1.Parameters.AddWithValue("@id", userId);
                cmd1.ExecuteNonQuery();

                // Now delete the user
                SqlCommand cmd2 = new SqlCommand("DELETE FROM users WHERE userid=@id", conn);
                cmd2.Parameters.AddWithValue("@id", userId);
                cmd2.ExecuteNonQuery();
            }

            BindUsers(txtSearch.Text.Trim());
        }

    }
}