using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MovieTicketingSystem
{
    public partial class UserTicket : Page
    {
        private readonly string conStr = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUsers();
                txtUsername.Text = "";
                txtLast6Months.Text = "Ticket records from last 6 months";
                LoadAllUserTickets();
            }
        }

        private void LoadUsers()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"
                    SELECT UserID,
                           UserID || ' - ' || Username AS UserDisplay
                    FROM USERS
                    ORDER BY UserID";

                using (OracleCommand cmd = new OracleCommand(query, con))
                using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlUserID.DataSource = dt;
                    ddlUserID.DataTextField = "UserDisplay";
                    ddlUserID.DataValueField = "UserID";
                    ddlUserID.DataBind();

                    ddlUserID.Items.Insert(0, new ListItem("-- Select UserID --", ""));
                }
            }
        }

        private void LoadSelectedUserDetails()
        {
            txtUsername.Text = "";

            if (string.IsNullOrWhiteSpace(ddlUserID.SelectedValue))
                return;

            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"
                    SELECT Username
                    FROM USERS
                    WHERE UserID = :UserID";

                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(":UserID", OracleDbType.Int32).Value = Convert.ToInt32(ddlUserID.SelectedValue);

                    con.Open();
                    using (OracleDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtUsername.Text = dr["Username"].ToString();
                        }
                    }
                }
            }
        }

        private void LoadAllUserTickets()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"
                    SELECT u.UserID,
                           u.Username,
                           u.UserAddress,
                           t.TicketID,
                           TO_CHAR(t.BookingTime, 'DD-MON-YYYY HH:MI AM') AS BookingTime,
                           TO_CHAR(s.ShowDate, 'DD-MON-YYYY') AS ShowDate,
                           s.ShowTime,
                           m.MovieTitle
                    FROM USERS u
                    JOIN Ticket t ON u.UserID = t.UserID
                    JOIN ""SHOW"" s ON t.ShowID = s.ShowID
                    JOIN Movie m ON s.MovieID = m.MovieID
                    WHERE t.BookingTime >= ADD_MONTHS(SYSDATE, -6)
                    ORDER BY t.BookingTime";

                using (OracleCommand cmd = new OracleCommand(query, con))
                using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvUserTicket.DataSource = dt;
                    gvUserTicket.DataBind();
                }
            }
        }

        private void LoadUserTicketsByUserID()
        {
            if (string.IsNullOrWhiteSpace(ddlUserID.SelectedValue))
            {
                LoadAllUserTickets();
                return;
            }

            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"
                    SELECT u.UserID,
                           u.Username,
                           u.UserAddress,
                           t.TicketID,
                           TO_CHAR(t.BookingTime, 'DD-MON-YYYY HH:MI AM') AS BookingTime,
                           TO_CHAR(s.ShowDate, 'DD-MON-YYYY') AS ShowDate,
                           s.ShowTime,
                           m.MovieTitle
                    FROM USERS u
                    JOIN Ticket t ON u.UserID = t.UserID
                    JOIN ""SHOW"" s ON t.ShowID = s.ShowID
                    JOIN Movie m ON s.MovieID = m.MovieID
                    WHERE u.UserID = :UserID
                      AND t.BookingTime >= ADD_MONTHS(SYSDATE, -6)
                    ORDER BY t.BookingTime";

                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(":UserID", OracleDbType.Int32).Value = Convert.ToInt32(ddlUserID.SelectedValue);

                    using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvUserTicket.DataSource = dt;
                        gvUserTicket.DataBind();
                    }
                }
            }
        }

        protected void ddlUserID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ddlUserID.SelectedValue))
            {
                txtUsername.Text = "";
            }
            else
            {
                LoadSelectedUserDetails();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadSelectedUserDetails();
            LoadUserTicketsByUserID();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlUserID.SelectedIndex = 0;
            txtUsername.Text = "";
            txtLast6Months.Text = "Ticket records from last 6 months";
            LoadAllUserTickets();
        }
    }
}
