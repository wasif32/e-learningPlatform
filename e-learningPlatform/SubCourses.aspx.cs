//using System;
//using System.Configuration;
//using System.Data;
//using System.Data.SqlClient;
//using System.Web.UI.WebControls;

//namespace e_learningPlatform
//{
//    public partial class SubCourse : System.Web.UI.Page
//    {
//        // Private field for connection string
//        private readonly string connectionString = ConfigurationManager.ConnectionStrings["dbcon"].ConnectionString;

//        protected void Page_Load(object sender, EventArgs e)
//        {
//            if (!IsPostBack)
//            {
//                // 1. Populate Master Course dropdown on initial load
//                PopulateMasterCourseDropdown();
//                // 2. Load sub-course data into the GridView
//                BindGrid();
//            }
//        }

//        private void PopulateMasterCourseDropdown()
//        {
//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                string query = "SELECT mastercourseid, name FROM mastercourse WHERE status = 'Active' ORDER BY name";
//                SqlCommand cmd = new SqlCommand(query, conn);

//                try
//                {
//                    conn.Open();
//                    ddlMasterCourse.DataSource = cmd.ExecuteReader();
//                    ddlMasterCourse.DataTextField = "name";
//                    ddlMasterCourse.DataValueField = "mastercourseid"; // Use ID for value
//                    ddlMasterCourse.DataBind();
//                }
//                catch (Exception ex)
//                {
//                    // Handle exception (e.g., log it)
//                    // Console.WriteLine(ex.Message);
//                }
//            }
//        }

//        protected void btnAddSubCourse_Click(object sender, EventArgs e)
//        {
//            if (string.IsNullOrWhiteSpace(txtCourseName.Text) || string.IsNullOrWhiteSpace(txtPrice.Text))
//            {
//                return;
//            }

//            // Get values from controls
//            int masterCourseId = int.Parse(ddlMasterCourse.SelectedValue);
//            string courseName = txtCourseName.Text.Trim();
//            string imageUrl = txtImageUrl.Text.Trim();
//            decimal price = decimal.Parse(txtPrice.Text.Trim());
//            string status = ddlStatus.SelectedValue;

//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                // SQL INSERT query using parameters for security
//                string query = @"INSERT INTO subcourse (mastercourseid, name, image, price, status) 
//                                 VALUES (@MasterCourseId, @Name, @Image, @Price, @Status)";
//                SqlCommand cmd = new SqlCommand(query, conn);

//                try
//                {
//                    // Add parameters
//                    cmd.Parameters.AddWithValue("@MasterCourseId", masterCourseId);
//                    cmd.Parameters.AddWithValue("@Name", courseName);
//                    cmd.Parameters.AddWithValue("@Image", imageUrl);
//                    cmd.Parameters.AddWithValue("@Price", price);
//                    cmd.Parameters.AddWithValue("@Status", status);

//                    conn.Open();
//                    cmd.ExecuteNonQuery();

//                    // Reset form and grid
//                    txtCourseName.Text = "";
//                    txtImageUrl.Text = "";
//                    txtPrice.Text = "";
//                    pnlAddSubCourse.Visible = false;
//                    BindGrid();
//                }
//                catch (Exception ex)
//                {
//                    // Handle exception
//                    // Console.WriteLine(ex.Message);
//                }
//            }
//        }

//        protected void GridSubCourses_RowCommand(object sender, GridViewCommandEventArgs e)
//        {
//            if (e.CommandName == "DeleteCourse")
//            {
//                // The CommandArgument is the subcourseid (aliased as 'Id')
//                if (int.TryParse(e.CommandArgument.ToString(), out int subCourseId))
//                {
//                    using (SqlConnection conn = new SqlConnection(connectionString))
//                    {
//                        // Simple DELETE query using a parameter for safety
//                        string deleteQuery = "DELETE FROM subcourse WHERE subcourseid = @Id";
//                        SqlCommand cmd = new SqlCommand(deleteQuery, conn);
//                        cmd.Parameters.AddWithValue("@Id", subCourseId);

//                        try
//                        {
//                            conn.Open();
//                            int rowsAffected = cmd.ExecuteNonQuery();
//                            if (rowsAffected > 0)
//                            {
//                                BindGrid(); // Refresh the grid
//                            }
//                        }
//                        catch (Exception ex)
//                        {
//                            // Handle exception
//                            // Console.WriteLine(ex.Message);
//                        }
//                    }
//                }
//            }
//        }

//        private void BindGrid()
//        {
//            // SQL Query to join subcourse and mastercourse to get the Master Course NAME
//            string query = @"
//                SELECT 
//                    s.subcourseid AS Id, 
//                    s.name AS Name, 
//                    m.name AS MasterCourse, 
//                    s.price AS Price, 
//                    s.image AS ImageUrl, 
//                    s.status AS Status 
//                FROM subcourse s
//                JOIN mastercourse m ON s.mastercourseid = m.mastercourseid 
//                ORDER BY s.name";

//            // If search text is present, modify the query
//            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
//            {
//                query = @"
//                    SELECT 
//                        s.subcourseid AS Id, 
//                        s.name AS Name, 
//                        m.name AS MasterCourse, 
//                        s.price AS Price, 
//                        s.image AS ImageUrl, 
//                        s.status AS Status 
//                    FROM subcourse s
//                    JOIN mastercourse m ON s.mastercourseid = m.mastercourseid 
//                    WHERE s.name LIKE @SearchTerm OR m.name LIKE @SearchTerm
//                    ORDER BY s.name";
//            }

//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                SqlCommand cmd = new SqlCommand(query, conn);

//                // Add search parameter if needed
//                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
//                {
//                    cmd.Parameters.AddWithValue("@SearchTerm", "%" + txtSearch.Text.Trim() + "%");
//                }

//                SqlDataAdapter da = new SqlDataAdapter(cmd);
//                DataTable dt = new DataTable();

//                try
//                {
//                    da.Fill(dt);
//                    GridSubCourses.DataSource = dt;
//                    GridSubCourses.DataBind();
//                }
//                catch (Exception ex)
//                {
//                    // Handle exception
//                    // Console.WriteLine(ex.Message);
//                }
//            }
//        }

//        protected void txtSearch_TextChanged(object sender, EventArgs e)
//        {
//            BindGrid(); // Re-bind the grid with the new search filter
//        }

//        protected void btnShowForm_Click(object sender, EventArgs e)
//        {
//            pnlAddSubCourse.Visible = true;
//        }

//        protected void btnCancel_Click(object sender, EventArgs e)
//        {
//            pnlAddSubCourse.Visible = false;
//        }
//    }
//}

using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace e_learningPlatform
{
    public partial class SubCourse : System.Web.UI.Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["dbcon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                PopulateMasterCourseDropdown();
                BindGrid();
            }
        }

        private void PopulateMasterCourseDropdown()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT mastercourseid, name FROM mastercourse WHERE status = 'Active' ORDER BY name";
                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    conn.Open();
                    ddlMasterCourse.DataSource = cmd.ExecuteReader();
                    ddlMasterCourse.DataTextField = "name";
                    ddlMasterCourse.DataValueField = "mastercourseid";
                    ddlMasterCourse.DataBind();
                }
                catch (Exception)
                {
                    // Error handling for DB connection/query failure
                }
            }
        }

        protected void btnAddSubCourse_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCourseName.Text) || string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price))
            {
                // Handle invalid price input if necessary
                return;
            }

            int masterCourseId = int.Parse(ddlMasterCourse.SelectedValue);
            string courseName = txtCourseName.Text.Trim();
            string imageUrl = txtImageUrl.Text.Trim();
            string status = ddlStatus.SelectedValue;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO subcourse (mastercourseid, name, image, price, status) 
                                 VALUES (@MasterCourseId, @Name, @Image, @Price, @Status)";
                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    cmd.Parameters.AddWithValue("@MasterCourseId", masterCourseId);
                    cmd.Parameters.AddWithValue("@Name", courseName);
                    cmd.Parameters.AddWithValue("@Image", imageUrl);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Status", status);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    txtCourseName.Text = "";
                    txtImageUrl.Text = "";
                    txtPrice.Text = "";
                    pnlAddSubCourse.Visible = false;
                    BindGrid();
                }
                catch (Exception)
                {
                    // Error handling for DB insertion failure
                }
            }
        }

        protected void GridSubCourses_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteCourse")
            {
                // Ensure the CommandArgument is not null or empty and is a valid integer.
                if (e.CommandArgument != null && int.TryParse(e.CommandArgument.ToString(), out int subCourseId))
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        try
                        {
                            // Use the specific table column name for deletion: 'subcourseid'
                            string deleteQuery = "DELETE FROM subcourse WHERE subcourseid = @Id";
                            SqlCommand cmd = new SqlCommand(deleteQuery, conn);

                            // Use AddWithValue to correctly handle the integer parameter
                            cmd.Parameters.AddWithValue("@Id", subCourseId);

                            conn.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                // Successfully deleted, refresh the grid
                                BindGrid();
                            }
                            // If rowsAffected is 0, the row was not found, but no error occurred.
                        }
                        catch (Exception)
                        {
                            // Error handling for DB deletion failure
                        }
                    }
                }
                // If parsing failed, silently ignore or log the error
            }
        }

        private void BindGrid()
        {
            string query = @"
                SELECT 
                    s.subcourseid AS Id, 
                    s.name AS Name, 
                    m.name AS MasterCourse, 
                    s.price AS Price, 
                    s.image AS ImageUrl, 
                    s.status AS Status 
                FROM subcourse s
                JOIN mastercourse m ON s.mastercourseid = m.mastercourseid 
                ORDER BY s.name";

            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                query = @"
                    SELECT 
                        s.subcourseid AS Id, 
                        s.name AS Name, 
                        m.name AS MasterCourse, 
                        s.price AS Price, 
                        s.image AS ImageUrl, 
                        s.status AS Status 
                    FROM subcourse s
                    JOIN mastercourse m ON s.mastercourseid = m.mastercourseid 
                    WHERE s.name LIKE @SearchTerm OR m.name LIKE @SearchTerm
                    ORDER BY s.name";
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);

                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    cmd.Parameters.AddWithValue("@SearchTerm", "%" + txtSearch.Text.Trim() + "%");
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                try
                {
                    da.Fill(dt);
                    GridSubCourses.DataSource = dt;
                    GridSubCourses.DataBind();
                }
                catch (Exception)
                {
                    // Error handling for DB read failure
                }
            }
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void btnShowForm_Click(object sender, EventArgs e)
        {
            pnlAddSubCourse.Visible = true;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            pnlAddSubCourse.Visible = false;
        }
    }
}