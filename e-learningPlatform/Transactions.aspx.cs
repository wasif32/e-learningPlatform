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
    public partial class Transactions : System.Web.UI.Page
    {
        string connString = ConfigurationManager.ConnectionStrings["DbCon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTransactions();
            }
        }

        private void LoadTransactions(string search = "", string status = "")
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = @"
                    SELECT t.transactionid, u.name, 
                           CASE WHEN t.itemtype='Course' THEN sc.name + ' Course' 
                                WHEN t.itemtype='Subscription' THEN s.subscriptiontype + ' Subscription' 
                                ELSE t.itemtype END as itemtype,
                           t.amount, t.transactiondate, t.paymentstatus
                    FROM transactions t
                    INNER JOIN users u ON t.userid = u.userid
                    LEFT JOIN subcourse sc ON t.itemtype='Course' AND t.itemid = sc.subcourseid
                    LEFT JOIN subscription s ON t.itemtype='Subscription' AND t.itemid = s.subscriptionid
                    WHERE (@search='' OR u.name LIKE '%' + @search + '%')
                      AND (@status='' OR t.paymentstatus = @status)
                    ORDER BY t.transactiondate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@search", search);
                cmd.Parameters.AddWithValue("@status", status);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvTransactions.DataSource = dt;
                gvTransactions.DataBind();
            }
        }

    }
}