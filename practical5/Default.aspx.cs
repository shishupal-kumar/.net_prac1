// Default.aspx.cs — Academic Calendar & Leave Management System
using System;
using System.Data;
using System.Web;

namespace AcademicLeaveSystem
{
    public partial class Default : System.Web.UI.Page
    {
        static DataTable leaveTable = new DataTable();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (leaveTable.Columns.Count == 0)
                {
                    leaveTable.Columns.Add("UserID");
                    leaveTable.Columns.Add("Reason");
                    leaveTable.Columns.Add("FromDate");
                    leaveTable.Columns.Add("ToDate");
                    leaveTable.Columns.Add("Status");
                }

                Session["UserID"] = "Student001";

                if (Request.Cookies["CalendarView"] == null)
                {
                    Response.Cookies["CalendarView"].Value = "Month";
                    Response.Cookies["CalendarView"].Expires = DateTime.Now.AddDays(7);
                }

                gvLeaves.DataSource = leaveTable;
                gvLeaves.DataBind();
            }
        }

        protected void btnApply_Click(object sender, EventArgs e)
        {
            string userId = Session["UserID"].ToString();
            string reason = txtReason.Text;
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;

            leaveTable.Rows.Add(userId, reason, fromDate, toDate, "Pending");

            gvLeaves.DataSource = leaveTable;
            gvLeaves.DataBind();
        }

        protected void Calendar1_DayRender(object sender, System.Web.UI.WebControls.DayRenderEventArgs e)
        {
            foreach (DataRow row in leaveTable.Rows)
            {
                DateTime from = DateTime.Parse(row["FromDate"].ToString());
                DateTime to = DateTime.Parse(row["ToDate"].ToString());

                if (e.Day.Date >= from && e.Day.Date <= to)
                {
                    e.Cell.BackColor = System.Drawing.Color.LightPink;
                    e.Cell.ToolTip = "Leave: " + row["Reason"];
                }
            }
        }
    }
}
