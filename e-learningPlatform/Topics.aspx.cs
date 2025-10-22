using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace e_learningPlatform
{
    public partial class Topics : System.Web.UI.Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["dbcon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Load initial Master Course dropdown
                PopulateMasterCourseDropdown();

                // Load initial Sub Course dropdown based on the first Master Course
                if (ddlMasterCourse.Items.Count > 0)
                {
                    PopulateSubCourseDropdown(ddlMasterCourse.SelectedValue);
                }

                BindGrid();
            }
        }

        private void PopulateMasterCourseDropdown()
        {
            ddlMasterCourse.Items.Clear();
            ddlMasterCourse.Items.Add(new ListItem("-- Select Master Course --", ""));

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
                    // Handle DB error
                }
            }
        }

        private void PopulateSubCourseDropdown(string masterCourseId)
        {
            ddlSubCourse.Items.Clear();
            ddlSubCourse.Items.Add(new ListItem("-- Select Sub Course --", ""));

            if (string.IsNullOrEmpty(masterCourseId))
            {
                // If no master course is selected, stop here
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Query to select Sub Courses based on the selected Master Course ID
                string query = "SELECT subcourseid, name FROM subcourse WHERE mastercourseid = @MasterCourseId AND status = 'Active' ORDER BY name";
                SqlCommand cmd = new SqlCommand(query, conn);

                // Use parameter to pass the Master Course ID safely
                cmd.Parameters.AddWithValue("@MasterCourseId", masterCourseId);

                try
                {
                    conn.Open();
                    ddlSubCourse.DataSource = cmd.ExecuteReader();
                    ddlSubCourse.DataTextField = "name";
                    ddlSubCourse.DataValueField = "subcourseid";
                    ddlSubCourse.DataBind();
                }
                catch (Exception)
                {
                    // Handle DB error
                }
            }
        }

        // Handle cascading dropdown logic
        protected void ddlMasterCourse_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Only update sub course dropdown if the add panel is visible
            if (pnlAddTopic.Visible)
            {
                PopulateSubCourseDropdown(ddlMasterCourse.SelectedValue);
            }
        }

        // Toggle inline add form
        protected void btnToggleAdd_Click(object sender, EventArgs e)
        {
            pnlAddTopic.Visible = !pnlAddTopic.Visible;
            if (pnlAddTopic.Visible)
            {
                // Re-populate dropdowns whenever the form is shown (in case new courses were added elsewhere)
                PopulateMasterCourseDropdown();
                if (ddlMasterCourse.Items.Count > 0)
                {
                    PopulateSubCourseDropdown(ddlMasterCourse.SelectedValue);
                }
            }
        }

        // Add topic
        protected void btnAddTopic_Click(object sender, EventArgs e)
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(txtTopicName.Text) ||
                string.IsNullOrEmpty(ddlMasterCourse.SelectedValue) ||
                string.IsNullOrEmpty(ddlSubCourse.SelectedValue))
            {
                return;
            }

            // Parse IDs
            if (!int.TryParse(ddlMasterCourse.SelectedValue, out int masterCourseId) ||
                !int.TryParse(ddlSubCourse.SelectedValue, out int subCourseId))
            {
                return;
            }

            string topicName = txtTopicName.Text.Trim();
            string videoUrl = txtVideoURL.Text.Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // SQL INSERT query using parameters for security
                string query = @"INSERT INTO topic (mastercourseid, subcourseid, name, videourl) 
                                 VALUES (@MasterCourseId, @SubCourseId, @Name, @VideoUrl)";
                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    // Add parameters
                    cmd.Parameters.AddWithValue("@MasterCourseId", masterCourseId);
                    cmd.Parameters.AddWithValue("@SubCourseId", subCourseId);
                    cmd.Parameters.AddWithValue("@Name", topicName);
                    cmd.Parameters.AddWithValue("@VideoUrl", videoUrl);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    // Success: Clear form and refresh grid
                    ClearForm();
                    pnlAddTopic.Visible = false;
                    BindGrid();
                }
                catch (Exception)
                {
                    // Handle DB error
                }
            }
        }

        private void ClearForm()
        {
            txtTopicName.Text = "";
            txtVideoURL.Text = "";
            ddlMasterCourse.SelectedIndex = 0;
            ddlSubCourse.SelectedIndex = 0;
        }

        // Search filter
        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        // Delete topic
        protected void gvTopics_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteTopic")
            {
                // CommandArgument is the topicid (aliased as 'Id')
                if (e.CommandArgument != null && int.TryParse(e.CommandArgument.ToString(), out int topicId))
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string deleteQuery = "DELETE FROM topic WHERE topicid = @Id";
                        SqlCommand cmd = new SqlCommand(deleteQuery, conn);
                        cmd.Parameters.AddWithValue("@Id", topicId);

                        try
                        {
                            conn.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                BindGrid(); // Refresh the grid
                            }
                        }
                        catch (Exception)
                        {
                            // Handle DB error
                        }
                    }
                }
            }
        }

        private void BindGrid()
        {
            // SQL Query to join all three tables to display names instead of IDs
            string query = @"
                SELECT 
                    t.topicid AS Id, 
                    t.name AS Name, 
                    mc.name AS MasterCourse, 
                    sc.name AS SubCourse, 
                    t.videourl AS VideoURL
                FROM topic t
                JOIN mastercourse mc ON t.mastercourseid = mc.mastercourseid
                JOIN subcourse sc ON t.subcourseid = sc.subcourseid
                ORDER BY mc.name, sc.name, t.name";

            // Modify query for search
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                query = @"
                    SELECT 
                        t.topicid AS Id, 
                        t.name AS Name, 
                        mc.name AS MasterCourse, 
                        sc.name AS SubCourse, 
                        t.videourl AS VideoURL
                    FROM topic t
                    JOIN mastercourse mc ON t.mastercourseid = mc.mastercourseid
                    JOIN subcourse sc ON t.subcourseid = sc.subcourseid
                    WHERE t.name LIKE @SearchTerm OR mc.name LIKE @SearchTerm OR sc.name LIKE @SearchTerm
                    ORDER BY mc.name, sc.name, t.name";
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
                    gvTopics.DataSource = dt;
                    gvTopics.DataBind();
                }
                catch (Exception)
                {
                    // Handle DB error
                }
            }
        }
    }
}