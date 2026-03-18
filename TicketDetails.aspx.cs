using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace MovieTicketingSystem
{
    public partial class TicketDetails : Page
    {
        private readonly string conStr =
            ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUsers();
                LoadShows();
                LoadPrices();
                LoadGrid();
            }
        }

        private void LoadUsers()
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = @"SELECT UserID, UserID || ' - ' || TRIM(Username) AS UserDisplay
                                     FROM USERS
                                     ORDER BY UserID";

                    using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        ddlUser.DataSource = dt;
                        ddlUser.DataTextField = "UserDisplay";
                        ddlUser.DataValueField = "UserID";
                        ddlUser.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading users: " + ex.Message;
            }
        }

        private void LoadShows()
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = @"SELECT ShowID
                                     FROM SHOW
                                     ORDER BY ShowID";

                    using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dt.Columns.Add("ShowDisplay", typeof(string));

                        foreach (DataRow row in dt.Rows)
                        {
                            row["ShowDisplay"] = row["ShowID"].ToString();
                        }

                        ddlShow.DataSource = dt;
                        ddlShow.DataTextField = "ShowDisplay";
                        ddlShow.DataValueField = "ShowID";
                        ddlShow.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading shows: " + ex.Message;
            }
        }

        private void LoadPrices()
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = @"SELECT PriceID,
                                            PriceID || ' - Show ' || ShowID || ' - ' || TicketPrice AS PriceDisplay
                                     FROM Pricing
                                     ORDER BY PriceID";

                    using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        ddlPrice.DataSource = dt;
                        ddlPrice.DataTextField = "PriceDisplay";
                        ddlPrice.DataValueField = "PriceID";
                        ddlPrice.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading prices: " + ex.Message;
            }
        }

        private Dictionary<string, string> GetLookup(System.Web.UI.WebControls.DropDownList ddl)
        {
            Dictionary<string, string> lookup = new Dictionary<string, string>();

            foreach (System.Web.UI.WebControls.ListItem item in ddl.Items)
            {
                if (!lookup.ContainsKey(item.Value))
                    lookup.Add(item.Value, item.Text);
            }

            return lookup;
        }

        private void LoadGrid()
        {
            try
            {
                Dictionary<string, string> userLookup = GetLookup(ddlUser);
                Dictionary<string, string> showLookup = GetLookup(ddlShow);
                Dictionary<string, string> priceLookup = GetLookup(ddlPrice);

                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = @"SELECT TicketID, BookingTime, TicketStatus, PaymentStatus, UserID, ShowID, PriceID
                                     FROM Ticket
                                     ORDER BY TicketID";

                    using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                    {
                        DataTable rawDt = new DataTable();
                        da.Fill(rawDt);

                        DataTable displayDt = new DataTable();
                        displayDt.Columns.Add("TicketID");
                        displayDt.Columns.Add("BookingTimeText");
                        displayDt.Columns.Add("TicketStatus");
                        displayDt.Columns.Add("PaymentStatus");
                        displayDt.Columns.Add("UserDisplay");
                        displayDt.Columns.Add("ShowDisplay");
                        displayDt.Columns.Add("PriceDisplay");

                        foreach (DataRow row in rawDt.Rows)
                        {
                            string userId = row["UserID"].ToString();
                            string showId = row["ShowID"].ToString();
                            string priceId = row["PriceID"].ToString();

                            string bookingTimeText = "";
                            if (row["BookingTime"] != DBNull.Value)
                            {
                                DateTime bookingTime = Convert.ToDateTime(row["BookingTime"]);
                                bookingTimeText = bookingTime.ToString("dd-MMM-yyyy hh:mm tt");
                            }

                            displayDt.Rows.Add(
                                row["TicketID"].ToString(),
                                bookingTimeText,
                                row["TicketStatus"].ToString(),
                                row["PaymentStatus"].ToString(),
                                userLookup.ContainsKey(userId) ? userLookup[userId] : userId,
                                showLookup.ContainsKey(showId) ? showLookup[showId] : showId,
                                priceLookup.ContainsKey(priceId) ? priceLookup[priceId] : priceId
                            );
                        }

                        gvTickets.DataSource = displayDt;
                        gvTickets.DataBind();
                    }
                }

                lblMessage.Text = "";
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading tickets: " + ex.Message;
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            if (!ValidateInputs(out DateTime bookingTime))
                return;

            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string checkQuery = "SELECT COUNT(*) FROM Ticket WHERE TicketID = :TicketID";
                    using (OracleCommand checkCmd = new OracleCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.Add(":TicketID", OracleDbType.Int32).Value =
                            Convert.ToInt32(txtTicketID.Text.Trim());

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            lblMessage.Text = "TicketID already exists.";
                            return;
                        }
                    }

                    string insertQuery = @"INSERT INTO Ticket
                                           (TicketID, BookingTime, TicketStatus, PaymentStatus, UserID, ShowID, PriceID)
                                           VALUES
                                           (:TicketID, :BookingTime, :TicketStatus, :PaymentStatus, :UserID, :ShowID, :PriceID)";

                    using (OracleCommand cmd = new OracleCommand(insertQuery, con))
                    {
                        cmd.Parameters.Add(":TicketID", OracleDbType.Int32).Value = Convert.ToInt32(txtTicketID.Text.Trim());
                        cmd.Parameters.Add(":BookingTime", OracleDbType.Date).Value = bookingTime;
                        cmd.Parameters.Add(":TicketStatus", OracleDbType.Varchar2).Value = ddlTicketStatus.SelectedValue;
                        cmd.Parameters.Add(":PaymentStatus", OracleDbType.Varchar2).Value = ddlPaymentStatus.SelectedValue;
                        cmd.Parameters.Add(":UserID", OracleDbType.Int32).Value = Convert.ToInt32(ddlUser.SelectedValue);
                        cmd.Parameters.Add(":ShowID", OracleDbType.Int32).Value = Convert.ToInt32(ddlShow.SelectedValue);
                        cmd.Parameters.Add(":PriceID", OracleDbType.Int32).Value = Convert.ToInt32(ddlPrice.SelectedValue);

                        cmd.ExecuteNonQuery();
                    }
                }

                lblMessage.Text = "Ticket added successfully.";
                ClearFields();
                LoadGrid();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Insert failed: " + ex.Message;
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            if (!ValidateInputs(out DateTime bookingTime))
                return;

            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string updateQuery = @"UPDATE Ticket
                                           SET BookingTime = :BookingTime,
                                               TicketStatus = :TicketStatus,
                                               PaymentStatus = :PaymentStatus,
                                               UserID = :UserID,
                                               ShowID = :ShowID,
                                               PriceID = :PriceID
                                           WHERE TicketID = :TicketID";

                    using (OracleCommand cmd = new OracleCommand(updateQuery, con))
                    {
                        cmd.Parameters.Add(":BookingTime", OracleDbType.Date).Value = bookingTime;
                        cmd.Parameters.Add(":TicketStatus", OracleDbType.Varchar2).Value = ddlTicketStatus.SelectedValue;
                        cmd.Parameters.Add(":PaymentStatus", OracleDbType.Varchar2).Value = ddlPaymentStatus.SelectedValue;
                        cmd.Parameters.Add(":UserID", OracleDbType.Int32).Value = Convert.ToInt32(ddlUser.SelectedValue);
                        cmd.Parameters.Add(":ShowID", OracleDbType.Int32).Value = Convert.ToInt32(ddlShow.SelectedValue);
                        cmd.Parameters.Add(":PriceID", OracleDbType.Int32).Value = Convert.ToInt32(ddlPrice.SelectedValue);
                        cmd.Parameters.Add(":TicketID", OracleDbType.Int32).Value = Convert.ToInt32(txtTicketID.Text.Trim());

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            lblMessage.Text = "Ticket updated successfully.";
                            ClearFields();
                            LoadGrid();
                        }
                        else
                        {
                            lblMessage.Text = "No ticket found for update.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Update failed: " + ex.Message;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            ClearFields();
        }

        protected void gvTickets_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectRow")
            {
                LoadSelectedRecord(Convert.ToInt32(e.CommandArgument));
            }
            else if (e.CommandName == "DeleteRow")
            {
                DeleteSelectedRecord(Convert.ToInt32(e.CommandArgument));
            }
        }

        private void LoadSelectedRecord(int ticketId)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string query = @"SELECT TicketID, BookingTime, TicketStatus, PaymentStatus, UserID, ShowID, PriceID
                                     FROM Ticket
                                     WHERE TicketID = :TicketID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":TicketID", OracleDbType.Int32).Value = ticketId;

                        using (OracleDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtTicketID.Text = dr["TicketID"].ToString();

                                if (dr["BookingTime"] != DBNull.Value)
                                {
                                    DateTime bookingTime = Convert.ToDateTime(dr["BookingTime"]);
                                    txtBookingTime.Text = bookingTime.ToString("dd-MMM-yyyy hh:mm tt");
                                }

                                if (ddlTicketStatus.Items.FindByValue(dr["TicketStatus"].ToString()) != null)
                                    ddlTicketStatus.SelectedValue = dr["TicketStatus"].ToString();

                                if (ddlPaymentStatus.Items.FindByValue(dr["PaymentStatus"].ToString()) != null)
                                    ddlPaymentStatus.SelectedValue = dr["PaymentStatus"].ToString();

                                if (ddlUser.Items.FindByValue(dr["UserID"].ToString()) != null)
                                    ddlUser.SelectedValue = dr["UserID"].ToString();

                                if (ddlShow.Items.FindByValue(dr["ShowID"].ToString()) != null)
                                    ddlShow.SelectedValue = dr["ShowID"].ToString();

                                if (ddlPrice.Items.FindByValue(dr["PriceID"].ToString()) != null)
                                    ddlPrice.SelectedValue = dr["PriceID"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Selection failed: " + ex.Message;
            }
        }

        private void DeleteSelectedRecord(int ticketId)
        {
            lblMessage.Text = "";

            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string deleteQuery = "DELETE FROM Ticket WHERE TicketID = :TicketID";
                    using (OracleCommand cmd = new OracleCommand(deleteQuery, con))
                    {
                        cmd.Parameters.Add(":TicketID", OracleDbType.Int32).Value = ticketId;

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            lblMessage.Text = "Ticket deleted successfully.";
                            ClearFields();
                            LoadGrid();
                        }
                        else
                        {
                            lblMessage.Text = "No ticket found for deletion.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Delete failed: " + ex.Message;
            }
        }

        private bool ValidateInputs(out DateTime bookingTime)
        {
            bookingTime = DateTime.MinValue;

            if (string.IsNullOrWhiteSpace(txtTicketID.Text) ||
                string.IsNullOrWhiteSpace(txtBookingTime.Text) ||
                ddlUser.Items.Count == 0 ||
                ddlShow.Items.Count == 0 ||
                ddlPrice.Items.Count == 0)
            {
                lblMessage.Text = "All fields are required.";
                return false;
            }

            if (!int.TryParse(txtTicketID.Text.Trim(), out _))
            {
                lblMessage.Text = "TicketID must be numeric.";
                return false;
            }

            if (!DateTime.TryParseExact(
                    txtBookingTime.Text.Trim(),
                    new[] { "dd-MMM-yyyy hh:mm tt", "d-MMM-yyyy hh:mm tt" },
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out bookingTime))
            {
                lblMessage.Text = "BookingTime must be like 20-MAR-2026 06:30 PM.";
                return false;
            }

            return true;
        }

        private void ClearFields()
        {
            txtTicketID.Text = "";
            txtBookingTime.Text = "";

            if (ddlTicketStatus.Items.Count > 0)
                ddlTicketStatus.SelectedIndex = 0;

            if (ddlPaymentStatus.Items.Count > 0)
                ddlPaymentStatus.SelectedIndex = 0;

            if (ddlUser.Items.Count > 0)
                ddlUser.SelectedIndex = 0;

            if (ddlShow.Items.Count > 0)
                ddlShow.SelectedIndex = 0;

            if (ddlPrice.Items.Count > 0)
                ddlPrice.SelectedIndex = 0;
        }
    }
}