using e_learningPlatform;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace e_learningPlatform
{
    public partial class Dashboard : System.Web.UI.Page
    {
        // JSON data for charts
        public string UserStatusJson { get; set; }
        public string RevenueJson { get; set; }

        SqlConnection conn;
        protected void Page_Load(object sender, EventArgs e)
        {
            string cstring = ConfigurationManager.ConnectionStrings["dbcon"].ConnectionString;
            conn = new SqlConnection(cstring);
            conn.Open();

            if (!IsPostBack)
            {
                LoadDashboard();
            }
        }
            private void LoadDashboard()
        {
                // --- Counts ---
                lblActiveUsers.Text = new SqlCommand("SELECT COUNT(*) FROM users WHERE status='Active'", conn).ExecuteScalar().ToString();
                lblInactiveUsers.Text = new SqlCommand("SELECT COUNT(*) FROM users WHERE status='Inactive'", conn).ExecuteScalar().ToString();
                lblMasterCourses.Text = new SqlCommand("SELECT COUNT(*) FROM mastercourse", conn).ExecuteScalar().ToString();
                lblSubCourses.Text = new SqlCommand("SELECT COUNT(*) FROM subcourse", conn).ExecuteScalar().ToString();

                // --- Recent Transactions ---
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT TOP 5 
                        u.name AS username, 
                        t.itemtype, 
                        t.amount, 
                        t.paymentstatus, 
                        t.transactiondate
                    FROM transactions t
                    JOIN users u ON t.userid = u.userid
                    ORDER BY t.transactiondate DESC
                ", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridRecentTransactions.DataSource = dt;
                GridRecentTransactions.DataBind();

                // --- User Status Chart Data ---
                int activeUsers = Convert.ToInt32(new SqlCommand("SELECT COUNT(*) FROM users WHERE status='Active'", conn).ExecuteScalar());
                int inactiveUsers = Convert.ToInt32(new SqlCommand("SELECT COUNT(*) FROM users WHERE status='Inactive'", conn).ExecuteScalar());
                var userStatusData = new { labels = new[] { "Active", "Inactive" }, values = new[] { activeUsers, inactiveUsers } };
                UserStatusJson = new JavaScriptSerializer().Serialize(userStatusData);

                // --- Revenue Chart Data ---
                SqlDataAdapter daRev = new SqlDataAdapter(@"
                    SELECT s.subscriptiontype, SUM(t.amount) as total
                    FROM transactions t
                    JOIN subscription s ON t.itemtype='Subscription' AND t.itemid = s.subscriptionid
                    GROUP BY s.subscriptiontype
                ", conn);
                DataTable dtRev = new DataTable();
                daRev.Fill(dtRev);

                List<string> labels = new List<string>();
                List<decimal> values = new List<decimal>();

                foreach (DataRow row in dtRev.Rows)
                {
                    labels.Add(row["subscriptiontype"].ToString());
                    values.Add(Convert.ToDecimal(row["total"]));
                }

                var revenueData = new { labels = labels, values = values };
                RevenueJson = new JavaScriptSerializer().Serialize(revenueData);
            }
        }

    }