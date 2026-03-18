using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace MovieTicketingSystem
{
    public partial class ShowtimesDetails : Page
    {
        private readonly string conStr =
            ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovies();
                LoadHalls();
                LoadGrid();
            }
        }

        private void LoadMovies()
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = @"
                        SELECT MovieID,
                               MovieID || ' - ' || TRIM(MovieTitle) AS MovieDisplay
                        FROM Movie
                        ORDER BY MovieID";

                    using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        ddlMovie.DataSource = dt;
                        ddlMovie.DataTextField = "MovieDisplay";
                        ddlMovie.DataValueField = "MovieID";
                        ddlMovie.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading movies: " + ex.Message;
            }
        }

        private void LoadHalls()
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = @"
                        SELECT h.HallID,
                               h.HallID || ' - ' || TRIM(h.HallName) || ' (' || TRIM(t.TheaterName) || ')' AS HallDisplay
                        FROM Hall h
                        INNER JOIN Theater t ON h.TheaterID = t.TheaterID
                        ORDER BY h.HallID";

                    using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        ddlHall.DataSource = dt;
                        ddlHall.DataTextField = "HallDisplay";
                        ddlHall.DataValueField = "HallID";
                        ddlHall.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading halls: " + ex.Message;
            }
        }

        private Dictionary<string, string> GetMovieLookup()
        {
            Dictionary<string, string> movieLookup = new Dictionary<string, string>();

            foreach (System.Web.UI.WebControls.ListItem item in ddlMovie.Items)
            {
                if (!movieLookup.ContainsKey(item.Value))
                    movieLookup.Add(item.Value, item.Text);
            }

            return movieLookup;
        }

        private Dictionary<string, string> GetHallLookup()
        {
            Dictionary<string, string> hallLookup = new Dictionary<string, string>();

            foreach (System.Web.UI.WebControls.ListItem item in ddlHall.Items)
            {
                if (!hallLookup.ContainsKey(item.Value))
                    hallLookup.Add(item.Value, item.Text);
            }

            return hallLookup;
        }

        private string ExtractLeadingNumber(object value)
        {
            if (value == null || value == DBNull.Value)
                return "";

            string raw = value.ToString().Trim();

            if (raw == "")
                return "";

            int i = 0;
            while (i < raw.Length && char.IsDigit(raw[i]))
            {
                i++;
            }

            if (i > 0)
                return raw.Substring(0, i);

            return raw;
        }

        private string FormatDateValue(object value)
        {
            if (value == null || value == DBNull.Value)
                return "";

            DateTime dt;
            if (DateTime.TryParse(value.ToString(), out dt))
                return dt.ToString("dd-MMM-yyyy").ToUpper();

            return value.ToString();
        }

        private string FormatTimeValue(object value)
        {
            if (value == null || value == DBNull.Value)
                return "";

            DateTime dt;
            if (DateTime.TryParse(value.ToString(), out dt))
                return dt.ToString("hh:mm tt");

            return value.ToString();
        }

        private void LoadGrid()
        {
            try
            {
                Dictionary<string, string> movieLookup = GetMovieLookup();
                Dictionary<string, string> hallLookup = GetHallLookup();

                using (OracleConnection con = new OracleConnection(conStr))
                {
                    // RAW LOAD ONLY - no joins, no TO_NUMBER, no risky SQL conversions
                    string query = @"
                        SELECT ShowID, ShowDate, ShowTime, MovieID, HallID
                        FROM SHOW
                        ORDER BY ShowID";

                    using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                    {
                        DataTable rawDt = new DataTable();
                        da.Fill(rawDt);

                        DataTable displayDt = new DataTable();
                        displayDt.Columns.Add("ShowID");
                        displayDt.Columns.Add("ShowDateText");
                        displayDt.Columns.Add("ShowTimeText");
                        displayDt.Columns.Add("MovieDisplay");
                        displayDt.Columns.Add("HallDisplay");

                        foreach (DataRow row in rawDt.Rows)
                        {
                            string rawMovieId = ExtractLeadingNumber(row["MovieID"]);
                            string rawHallId = ExtractLeadingNumber(row["HallID"]);

                            string movieDisplay = movieLookup.ContainsKey(rawMovieId)
                                ? movieLookup[rawMovieId]
                                : row["MovieID"].ToString();

                            string hallDisplay = hallLookup.ContainsKey(rawHallId)
                                ? hallLookup[rawHallId]
                                : row["HallID"].ToString();

                            displayDt.Rows.Add(
                                row["ShowID"].ToString(),
                                FormatDateValue(row["ShowDate"]),
                                FormatTimeValue(row["ShowTime"]),
                                movieDisplay,
                                hallDisplay
                            );
                        }

                        gvShowtimes.DataSource = displayDt;
                        gvShowtimes.DataBind();
                    }
                }

                lblMessage.Text = "";
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading showtimes: " + ex.Message;
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            if (!ValidateInputs(out DateTime parsedDate, out DateTime parsedTime))
                return;

            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string checkQuery = "SELECT COUNT(*) FROM SHOW WHERE ShowID = :ShowID";
                    using (OracleCommand checkCmd = new OracleCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.Add(":ShowID", OracleDbType.Int32).Value =
                            Convert.ToInt32(txtShowID.Text.Trim());

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            lblMessage.Text = "ShowID already exists.";
                            return;
                        }
                    }

                    string insertQuery = @"
                        INSERT INTO SHOW (ShowID, ShowDate, ShowTime, MovieID, HallID)
                        VALUES (:ShowID, :ShowDate, :ShowTime, :MovieID, :HallID)";

                    using (OracleCommand cmd = new OracleCommand(insertQuery, con))
                    {
                        cmd.Parameters.Add(":ShowID", OracleDbType.Int32).Value =
                            Convert.ToInt32(txtShowID.Text.Trim());

                        cmd.Parameters.Add(":ShowDate", OracleDbType.Date).Value = parsedDate.Date;
                        cmd.Parameters.Add(":ShowTime", OracleDbType.Date).Value = parsedTime;

                        cmd.Parameters.Add(":MovieID", OracleDbType.Int32).Value =
                            Convert.ToInt32(ddlMovie.SelectedValue);

                        cmd.Parameters.Add(":HallID", OracleDbType.Int32).Value =
                            Convert.ToInt32(ddlHall.SelectedValue);

                        cmd.ExecuteNonQuery();
                    }
                }

                lblMessage.Text = "Showtime added successfully.";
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

            if (!ValidateInputs(out DateTime parsedDate, out DateTime parsedTime))
                return;

            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string updateQuery = @"
                        UPDATE SHOW
                        SET ShowDate = :ShowDate,
                            ShowTime = :ShowTime,
                            MovieID = :MovieID,
                            HallID = :HallID
                        WHERE ShowID = :ShowID";

                    using (OracleCommand cmd = new OracleCommand(updateQuery, con))
                    {
                        cmd.Parameters.Add(":ShowDate", OracleDbType.Date).Value = parsedDate.Date;
                        cmd.Parameters.Add(":ShowTime", OracleDbType.Date).Value = parsedTime;
                        cmd.Parameters.Add(":MovieID", OracleDbType.Int32).Value = Convert.ToInt32(ddlMovie.SelectedValue);
                        cmd.Parameters.Add(":HallID", OracleDbType.Int32).Value = Convert.ToInt32(ddlHall.SelectedValue);
                        cmd.Parameters.Add(":ShowID", OracleDbType.Int32).Value = Convert.ToInt32(txtShowID.Text.Trim());

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            lblMessage.Text = "Showtime updated successfully.";
                            ClearFields();
                            LoadGrid();
                        }
                        else
                        {
                            lblMessage.Text = "No showtime found for update.";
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

        protected void gvShowtimes_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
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

        private void LoadSelectedRecord(int showId)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string query = @"
                        SELECT ShowID, ShowDate, ShowTime, MovieID, HallID
                        FROM SHOW
                        WHERE ShowID = :ShowID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":ShowID", OracleDbType.Int32).Value = showId;

                        using (OracleDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtShowID.Text = dr["ShowID"].ToString();
                                txtShowDate.Text = FormatDateValue(dr["ShowDate"]);
                                txtShowTime.Text = FormatTimeValue(dr["ShowTime"]);

                                string cleanMovieId = ExtractLeadingNumber(dr["MovieID"]);
                                string cleanHallId = ExtractLeadingNumber(dr["HallID"]);

                                if (!string.IsNullOrWhiteSpace(cleanMovieId) && ddlMovie.Items.FindByValue(cleanMovieId) != null)
                                    ddlMovie.SelectedValue = cleanMovieId;

                                if (!string.IsNullOrWhiteSpace(cleanHallId) && ddlHall.Items.FindByValue(cleanHallId) != null)
                                    ddlHall.SelectedValue = cleanHallId;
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

        private void DeleteSelectedRecord(int showId)
        {
            lblMessage.Text = "";

            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();
                    OracleTransaction transaction = con.BeginTransaction();

                    try
                    {
                        string deleteTicketQuery = "DELETE FROM Ticket WHERE ShowID = :ShowID";
                        using (OracleCommand cmdTicket = new OracleCommand(deleteTicketQuery, con))
                        {
                            cmdTicket.Transaction = transaction;
                            cmdTicket.Parameters.Add(":ShowID", OracleDbType.Int32).Value = showId;
                            cmdTicket.ExecuteNonQuery();
                        }

                        string deletePricingQuery = "DELETE FROM Pricing WHERE ShowID = :ShowID";
                        using (OracleCommand cmdPricing = new OracleCommand(deletePricingQuery, con))
                        {
                            cmdPricing.Transaction = transaction;
                            cmdPricing.Parameters.Add(":ShowID", OracleDbType.Int32).Value = showId;
                            cmdPricing.ExecuteNonQuery();
                        }

                        string deleteShowQuery = "DELETE FROM SHOW WHERE ShowID = :ShowID";
                        using (OracleCommand cmdShow = new OracleCommand(deleteShowQuery, con))
                        {
                            cmdShow.Transaction = transaction;
                            cmdShow.Parameters.Add(":ShowID", OracleDbType.Int32).Value = showId;

                            int rows = cmdShow.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                transaction.Commit();
                                lblMessage.Text = "Showtime deleted successfully.";
                                ClearFields();
                                LoadGrid();
                            }
                            else
                            {
                                transaction.Rollback();
                                lblMessage.Text = "No showtime found for deletion.";
                            }
                        }
                    }
                    catch (Exception ex1)
                    {
                        transaction.Rollback();
                        lblMessage.Text = "Delete failed: " + ex1.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Delete failed: " + ex.Message;
            }
        }

        private bool ValidateInputs(out DateTime parsedDate, out DateTime parsedTime)
        {
            parsedDate = DateTime.MinValue;
            parsedTime = DateTime.MinValue;

            if (string.IsNullOrWhiteSpace(txtShowID.Text) ||
                string.IsNullOrWhiteSpace(txtShowDate.Text) ||
                string.IsNullOrWhiteSpace(txtShowTime.Text) ||
                ddlMovie.Items.Count == 0 ||
                ddlHall.Items.Count == 0)
            {
                lblMessage.Text = "All fields are required.";
                return false;
            }

            if (!int.TryParse(txtShowID.Text.Trim(), out _))
            {
                lblMessage.Text = "ShowID must be numeric.";
                return false;
            }

            if (!DateTime.TryParseExact(
                    txtShowDate.Text.Trim(),
                    new[] { "dd-MMM-yyyy", "d-MMM-yyyy", "dd-MMM-yy" },
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out parsedDate))
            {
                lblMessage.Text = "ShowDate must be like 20-MAR-2026.";
                return false;
            }

            if (!DateTime.TryParseExact(
                    txtShowTime.Text.Trim(),
                    new[] { "hh:mm tt", "h:mm tt" },
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out parsedTime))
            {
                lblMessage.Text = "ShowTime must be like 06:30 PM.";
                return false;
            }

            return true;
        }

        private void ClearFields()
        {
            txtShowID.Text = "";
            txtShowDate.Text = "";
            txtShowTime.Text = "";

            if (ddlMovie.Items.Count > 0)
                ddlMovie.SelectedIndex = 0;

            if (ddlHall.Items.Count > 0)
                ddlHall.SelectedIndex = 0;
        }
    }
}