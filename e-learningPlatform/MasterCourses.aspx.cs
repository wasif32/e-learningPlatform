using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI.WebControls;

namespace e_learningPlatform
{
    public partial class MasterCourse : System.Web.UI.Page
    {
        private string connectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            connectionString = ConfigurationManager.ConnectionStrings["dbcon"].ConnectionString;

            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCourseName.Text))
            {
                return;
            }

            string courseName = txtCourseName.Text.Trim();
            string status = ddlStatus.SelectedValue;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand("insertmastercourse", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@name", courseName);
                    cmd.Parameters.AddWithValue("@status", status);

                    cmd.ExecuteNonQuery();

                    txtCourseName.Text = "";
                    BindGrid();
                }
                catch (Exception ex)
                {

                }
            }
        }

        protected void gvCourses_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteCourse")
            {
                var id = e.CommandArgument.ToString();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();

                        string deleteQuery = "DELETE FROM mastercourse WHERE mastercourseid = @Id";
                        SqlCommand cmd = new SqlCommand(deleteQuery, conn);

                        cmd.Parameters.AddWithValue("@Id", id);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            BindGrid();
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
        }

        private void BindGrid()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT mastercourseid AS Id, Name, Status FROM mastercourse ORDER BY Name";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dtFromDb = new DataTable();
                    da.Fill(dtFromDb);

                    gvCourses.DataSource = dtFromDb;
                    gvCourses.DataBind();

                    ViewState["Courses"] = dtFromDb;
                }
                catch (Exception ex)
                {

                }
            }
        }
    }
}