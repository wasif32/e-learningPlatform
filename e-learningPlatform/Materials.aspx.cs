using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI.WebControls;

namespace e_learningPlatform
{
    public partial class Materials : System.Web.UI.Page
    {
        string connString = ConfigurationManager.ConnectionStrings["DbCon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindMaterials();
                BindDropdowns();
            }
        }

        private void BindMaterials(string search = "")
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = @"SELECT m.materialid, 
                                        m.materialtype, 
                                        m.filepath,
                                        mc.name AS mastercoursename,
                                        sc.name AS subcoursename,
                                        t.name AS topicname
                                 FROM material m
                                 INNER JOIN mastercourse mc ON m.mastercourseid = mc.mastercourseid
                                 INNER JOIN subcourse sc ON m.subcourseid = sc.subcourseid
                                 INNER JOIN topic t ON m.topicid = t.topicid";

                if (!string.IsNullOrEmpty(search))
                    query += " WHERE t.name LIKE @search OR m.materialtype LIKE @search";

                SqlCommand cmd = new SqlCommand(query, conn);
                if (!string.IsNullOrEmpty(search))
                    cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvMaterials.DataSource = dt;
                gvMaterials.DataBind();
            }
        }

        private void BindDropdowns()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                // Master Courses
                SqlCommand cmdMaster = new SqlCommand("SELECT mastercourseid, name FROM mastercourse WHERE status='Active'", conn);
                ddlMasterCourse.DataSource = cmdMaster.ExecuteReader();
                ddlMasterCourse.DataTextField = "name";
                ddlMasterCourse.DataValueField = "mastercourseid";
                ddlMasterCourse.DataBind();
                ddlMasterCourse.Items.Insert(0, new ListItem("Select Master Course", ""));

                conn.Close(); conn.Open();

                // Sub Courses
                SqlCommand cmdSub = new SqlCommand("SELECT subcourseid, name FROM subcourse WHERE status='Active'", conn);
                ddlSubCourse.DataSource = cmdSub.ExecuteReader();
                ddlSubCourse.DataTextField = "name";
                ddlSubCourse.DataValueField = "subcourseid";
                ddlSubCourse.DataBind();
                ddlSubCourse.Items.Insert(0, new ListItem("Select Sub Course", ""));

                conn.Close(); conn.Open();

                // Topics
                SqlCommand cmdTopic = new SqlCommand("SELECT topicid, name FROM topic", conn);
                ddlTopic.DataSource = cmdTopic.ExecuteReader();
                ddlTopic.DataTextField = "name";
                ddlTopic.DataValueField = "topicid";
                ddlTopic.DataBind();
                ddlTopic.Items.Insert(0, new ListItem("Select Topic", ""));
            }
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            BindMaterials(txtSearch.Text.Trim());
        }

        protected void btnAddMaterial_Click(object sender, EventArgs e)
        {
            pnlAddMaterial.Visible = !pnlAddMaterial.Visible;
        }

        protected void btnUploadMaterial_Click(object sender, EventArgs e)
        {
            if (fileUpload.HasFile && ddlType.SelectedValue != "" && ddlMasterCourse.SelectedValue != "" &&
                ddlSubCourse.SelectedValue != "" && ddlTopic.SelectedValue != "")
            {
                string fileName = Path.GetFileName(fileUpload.FileName);
                string folderPath = Server.MapPath("~/uploads/");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string filePath = Path.Combine(folderPath, fileName);
                fileUpload.SaveAs(filePath);

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string query = @"INSERT INTO material (mastercourseid, subcourseid, topicid, materialtype, filepath)
                                     VALUES (@mastercourseid, @subcourseid, @topicid, @materialtype, @filepath)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@mastercourseid", ddlMasterCourse.SelectedValue);
                    cmd.Parameters.AddWithValue("@subcourseid", ddlSubCourse.SelectedValue);
                    cmd.Parameters.AddWithValue("@topicid", ddlTopic.SelectedValue);
                    cmd.Parameters.AddWithValue("@materialtype", ddlType.SelectedValue);
                    cmd.Parameters.AddWithValue("@filepath", "~/uploads/" + fileName);
                    cmd.ExecuteNonQuery();
                }

                pnlAddMaterial.Visible = false;
                BindMaterials();
            }
        }

        protected void gvMaterials_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteMaterial")
            {
                int materialId = Convert.ToInt32(e.CommandArgument);
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM material WHERE materialid=@id", conn);
                    cmd.Parameters.AddWithValue("@id", materialId);
                    cmd.ExecuteNonQuery();
                }
                BindMaterials();
            }
        }
    }
}
