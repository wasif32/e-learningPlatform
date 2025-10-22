using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace e_learningPlatform
{
    public partial class Login : System.Web.UI.Page
    {
        SqlConnection conn;
        protected void Page_Load(object sender, EventArgs e)
        {
            string cstring = ConfigurationManager.ConnectionStrings["dbcon"].ConnectionString;
            conn = new SqlConnection(cstring);
            conn.Open();
        }
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            string q = $"exec loginuser '{email}','{password}'";

            SqlCommand cmd = new SqlCommand(q, conn);

            try
            {
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    string role = dr["role"].ToString();

                    if (role.Equals("Admin"))
                    {
                        Session["Myuser"] = email;
                        Response.Write("<script>alert('Login Successfull')</script>");
                    }
                    else
                    {
                        Session["Myuser"] = email;
                        Response.Write("<script>alert('Login Successfull')</script>");
                    }
                }
                else
                {
                    Response.Write("<script>alert('Invalid email or password.');</script>");
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                Response.Write($"<script>alert('An error occurred during login: {ex.Message}');</script>");
            }

        }
    }
}