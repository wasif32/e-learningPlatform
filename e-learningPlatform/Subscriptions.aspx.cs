using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace e_learningPlatform
{
    public partial class Subscriptions : System.Web.UI.Page
    {
        private string connString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=e-LearningDB;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMasterCourses();
                LoadSubscriptions();
            }
        }

        protected void btnAddSubscription_Click(object sender, EventArgs e)
        {
            pnlAddForm.Visible = true;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            pnlAddForm.Visible = false;
            ClearForm();
        }

        private void LoadMasterCourses()
        {
            ddlMasterCourse.Items.Clear();
            ddlMasterCourse.Items.Add(new ListItem("Select master course", ""));

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = "SELECT mastercourseid, name FROM mastercourse";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        ddlMasterCourse.Items.Add(new ListItem(reader["name"].ToString(), reader["mastercourseid"].ToString()));
                    }
                }
            }
        }

        private void LoadSubscriptions()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string query = @"SELECT s.subscriptionid, s.subscriptiontype, s.amount, s.image,
                                 m.name AS mastercourse
                                 FROM subscription s
                                 INNER JOIN mastercourse m ON s.mastercourseid = m.mastercourseid";

                using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvSubscriptions.DataSource = dt;
                    gvSubscriptions.DataBind();
                }
            }
        }

        protected void ddlMasterCourse_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ddlMasterCourse.SelectedValue))
            {
                divSubCourses.Visible = true;
                chkSubCourses.Items.Clear();

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT subcourseid, name, price FROM subcourse WHERE mastercourseid=@masterId";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@masterId", Convert.ToInt32(ddlMasterCourse.SelectedValue));
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            string text = $"{reader["name"]} - ₹{reader["price"]}";
                            chkSubCourses.Items.Add(new ListItem(text, reader["subcourseid"].ToString()));
                        }
                    }
                }
            }
            else
            {
                divSubCourses.Visible = false;
            }
        }

        protected void btnCreateSubscription_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    string insertSub = @"INSERT INTO subscription 
                                         (subscriptiontype, amount, image, mastercourseid)
                                         VALUES (@type, @amount, @image, @masterId);
                                         SELECT SCOPE_IDENTITY();";

                    int subscriptionId;

                    using (SqlCommand cmd = new SqlCommand(insertSub, conn))
                    {
                        cmd.Parameters.AddWithValue("@type", ddlSubscriptionType.SelectedValue);
                        cmd.Parameters.AddWithValue("@amount", Convert.ToDecimal(txtAmount.Text));
                        cmd.Parameters.AddWithValue("@image", txtImageUrl.Text);
                        cmd.Parameters.AddWithValue("@masterId", Convert.ToInt32(ddlMasterCourse.SelectedValue));

                        subscriptionId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    foreach (ListItem item in chkSubCourses.Items)
                    {
                        if (item.Selected)
                        {
                            string insertLink = @"INSERT INTO subscriptionsubcourse (subscriptionid, subcourseid) VALUES (@subId, @subCourseId)";
                            using (SqlCommand cmd2 = new SqlCommand(insertLink, conn))
                            {
                                cmd2.Parameters.AddWithValue("@subId", subscriptionId);
                                cmd2.Parameters.AddWithValue("@subCourseId", Convert.ToInt32(item.Value));
                                cmd2.ExecuteNonQuery();
                            }
                        }
                    }
                }

                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Subscription created successfully!');", true);
                pnlAddForm.Visible = false;
                ClearForm();
                LoadSubscriptions();
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Error: {ex.Message}');", true);
            }
        }

        protected void gvSubscriptions_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteSub")
            {
                int subId = Convert.ToInt32(e.CommandArgument);

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    string delLinks = "DELETE FROM subscriptionsubcourse WHERE subscriptionid=@id";
                    using (SqlCommand cmd1 = new SqlCommand(delLinks, conn))
                    {
                        cmd1.Parameters.AddWithValue("@id", subId);
                        cmd1.ExecuteNonQuery();
                    }

                    string delSub = "DELETE FROM subscription WHERE subscriptionid=@id";
                    using (SqlCommand cmd2 = new SqlCommand(delSub, conn))
                    {
                        cmd2.Parameters.AddWithValue("@id", subId);
                        cmd2.ExecuteNonQuery();
                    }
                }

                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Subscription deleted successfully!');", true);
                LoadSubscriptions();
            }
        }

        private void ClearForm()
        {
            ddlSubscriptionType.SelectedIndex = 0;
            txtAmount.Text = "";
            txtImageUrl.Text = "";
            ddlMasterCourse.SelectedIndex = 0;
            chkSubCourses.Items.Clear();
            divSubCourses.Visible = false;
        }
    }
}
