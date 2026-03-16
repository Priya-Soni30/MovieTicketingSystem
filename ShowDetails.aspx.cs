using System;
using System.Configuration;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace MovieTicketingSystem
{
    public partial class ShowDetails : System.Web.UI.Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovieDropDown();
                LoadHallDropDown();
                LoadShows();
            }
        }

        private void LoadMovieDropDown()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"
                    SELECT 
                        MovieID,
                        MovieID || ' - ' || MovieTitle AS MovieDisplay
                    FROM Movie
                    ORDER BY MovieID";

                using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlMovieID.DataSource = dt;
                    ddlMovieID.DataTextField = "MovieDisplay";
                    ddlMovieID.DataValueField = "MovieID";
                    ddlMovieID.DataBind();
                }
            }

            ddlMovieID.Items.Insert(0, "-- Select Movie --");
        }

        private void LoadHallDropDown()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"
                    SELECT 
                        HallID,
                        HallID || ' - ' || HallName AS HallDisplay
                    FROM Hall
                    ORDER BY HallID";

                using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlHallID.DataSource = dt;
                    ddlHallID.DataTextField = "HallDisplay";
                    ddlHallID.DataValueField = "HallID";
                    ddlHallID.DataBind();
                }
            }

            ddlHallID.Items.Insert(0, "-- Select Hall --");
        }

        private void LoadShows()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"
            SELECT 
                ShowID,
                TO_CHAR(ShowDate, 'DD-MON-YY') AS ShowDateDisplay,
                ShowTime,
                MovieID,
                HallID
            FROM ""SHOW""
            ORDER BY ShowID";

                using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvShow.DataSource = dt;
                    gvShow.DataBind();
                }
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtShowID.Text.Trim() == "" ||
                txtShowDate.Text.Trim() == "" ||
                txtShowTime.Text.Trim() == "" ||
                ddlMovieID.SelectedIndex == 0 ||
                ddlHallID.SelectedIndex == 0)
            {
                ShowMessage("Please fill all fields.", true);
                return;
            }

            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = @"
                    INSERT INTO ""SHOW"" (ShowID, ShowDate, ShowTime, MovieID, HallID)
                    VALUES (:ShowID, TO_DATE(:ShowDate, 'DD-MON-YY'), :ShowTime, :MovieID, :HallID)";

                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(":ShowID", OracleDbType.Int32).Value = Convert.ToInt32(txtShowID.Text.Trim());
                    cmd.Parameters.Add(":ShowDate", OracleDbType.Varchar2).Value = txtShowDate.Text.Trim().ToUpper();
                    cmd.Parameters.Add(":ShowTime", OracleDbType.Varchar2).Value = txtShowTime.Text.Trim();
                    cmd.Parameters.Add(":MovieID", OracleDbType.Int32).Value = Convert.ToInt32(ddlMovieID.SelectedValue);
                    cmd.Parameters.Add(":HallID", OracleDbType.Int32).Value = Convert.ToInt32(ddlHallID.SelectedValue);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        ShowMessage("Show added successfully.", false);
                        ClearFields();
                        LoadShows();
                    }
                    catch (Exception ex)
                    {
                        ShowMessage("Error: " + ex.Message, true);
                    }
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtShowID.Text.Trim() == "" ||
                txtShowDate.Text.Trim() == "" ||
                txtShowTime.Text.Trim() == "" ||
                ddlMovieID.SelectedIndex == 0 ||
                ddlHallID.SelectedIndex == 0)
            {
                ShowMessage("Please fill all fields.", true);
                return;
            }

            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = @"
                    UPDATE ""SHOW""
                    SET ShowDate = TO_DATE(:ShowDate, 'DD-MON-YY'),
                        ShowTime = :ShowTime,
                        MovieID = :MovieID,
                        HallID = :HallID
                    WHERE ShowID = :ShowID";

                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(":ShowDate", OracleDbType.Varchar2).Value = txtShowDate.Text.Trim().ToUpper();
                    cmd.Parameters.Add(":ShowTime", OracleDbType.Varchar2).Value = txtShowTime.Text.Trim();
                    cmd.Parameters.Add(":MovieID", OracleDbType.Int32).Value = Convert.ToInt32(ddlMovieID.SelectedValue);
                    cmd.Parameters.Add(":HallID", OracleDbType.Int32).Value = Convert.ToInt32(ddlHallID.SelectedValue);
                    cmd.Parameters.Add(":ShowID", OracleDbType.Int32).Value = Convert.ToInt32(txtShowID.Text.Trim());

                    try
                    {
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            ShowMessage("Show updated successfully.", false);
                            ClearFields();
                            LoadShows();
                        }
                        else
                        {
                            ShowMessage("ShowID not found.", true);
                        }
                    }
                    catch (Exception ex)
                    {
                        ShowMessage("Error: " + ex.Message, true);
                    }
                }
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtShowID.Text.Trim() == "")
            {
                ShowMessage("Please enter ShowID.", true);
                return;
            }

            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = "DELETE FROM \"SHOW\" WHERE ShowID = :ShowID";

                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(":ShowID", OracleDbType.Int32).Value = Convert.ToInt32(txtShowID.Text.Trim());

                    try
                    {
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            ShowMessage("Show deleted successfully.", false);
                            ClearFields();
                            LoadShows();
                        }
                        else
                        {
                            ShowMessage("ShowID not found.", true);
                        }
                    }
                    catch (Exception ex)
                    {
                        ShowMessage("Error: " + ex.Message, true);
                    }
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            lblMessage.Text = "";
        }

        private void ClearFields()
        {
            txtShowID.Text = "";
            txtShowDate.Text = "";
            txtShowTime.Text = "";
            ddlMovieID.SelectedIndex = 0;
            ddlHallID.SelectedIndex = 0;
        }

        private void ShowMessage(string message, bool isError)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = isError ? System.Drawing.Color.Red : System.Drawing.Color.Green;
        }

        protected void gvShow_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtShowID.Text = gvShow.SelectedRow.Cells[0].Text;
            txtShowDate.Text = gvShow.SelectedRow.Cells[1].Text;
            txtShowTime.Text = gvShow.SelectedRow.Cells[2].Text;
            ddlMovieID.SelectedValue = gvShow.SelectedRow.Cells[3].Text;
            ddlHallID.SelectedValue = gvShow.SelectedRow.Cells[4].Text;
        }
    }
    }