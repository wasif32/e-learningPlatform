using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace e_learningPlatform
{
    public partial class Register : System.Web.UI.Page
    {
        SqlConnection conn;
        protected void Page_Load(object sender, EventArgs e)
        {
            string cstring = ConfigurationManager.ConnectionStrings["dbcon"].ConnectionString;
            conn = new SqlConnection(cstring);
            conn.Open();
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            // Get user input values
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string profile = null;

            string q1 = $"exec userexists '{email}'";
            SqlCommand c = new SqlCommand(q1, conn);
            SqlDataReader rdr = c.ExecuteReader();
            if (rdr.HasRows)
            {
                Response.Write("<script>alert('EmailId or Name already exists');</script>");
            }
            else
            {
                rdr.Close();
                //fileProfilePic.SaveAs(Server.MapPath("Profile/") + Path.GetFileName(fileProfilePic.FileName));
                //profile = "Profile/" + Path.GetFileName(fileProfilePic.FileName);
                if (fileProfilePic.HasFile)
                {
                    // IMPORTANT: Ensure the 'Profile' directory exists.
                    // This prevents the DirectoryNotFoundException if the directory is missing.
                    string uploadPath = Server.MapPath("~/Profile/");
                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }

                    // Save the file
                    string fileName = Path.GetFileName(fileProfilePic.FileName);
                    fileProfilePic.SaveAs(uploadPath + fileName);
                    profile = "Profile/" + fileName; // Set the path for the database
                }
                string q2 = $"exec insertuser '{name}','{email}','{password}','{profile}'";
                SqlCommand cmd = new SqlCommand(q2, conn);
                cmd.ExecuteNonQuery();
                Response.Write("<script>alert('Registration Successfull')</script>");
            }
            conn.Close();
        }
    }
}