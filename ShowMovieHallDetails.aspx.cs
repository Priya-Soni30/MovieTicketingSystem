using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace MovieTicketingSystem
{
    public partial class ShowMovieHallDetails : Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadShowMovieHallData();
            }
        }

        private void LoadShowMovieHallData()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"
                    SELECT s.ShowID,
                           s.ShowDate,
                           s.ShowTime,
                           m.MovieTitle,
                           h.HallName
                    FROM Show s
                    JOIN Movie m ON s.MovieID = m.MovieID
                    JOIN Hall h ON s.HallID = h.HallID
                    ORDER BY s.ShowDate, s.ShowTime";

                using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvShowMovieHall.DataSource = dt;
                    gvShowMovieHall.DataBind();
                }
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = @"
                        INSERT INTO Show
                        (ShowID, ShowDate, ShowTime, MovieID, HallID)
                        VALUES
                        (:ShowID, :ShowDate, :ShowTime, :MovieID, :HallID)";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":ShowID", OracleDbType.Int32).Value = Convert.ToInt32(txtShowID.Text.Trim());
                        cmd.Parameters.Add(":ShowDate", OracleDbType.Varchar2).Value = txtShowDate.Text.Trim();
                        cmd.Parameters.Add(":ShowTime", OracleDbType.Varchar2).Value = txtShowTime.Text.Trim();
                        cmd.Parameters.Add(":MovieID", OracleDbType.Int32).Value = Convert.ToInt32(txtMovieID.Text.Trim());
                        cmd.Parameters.Add(":HallID", OracleDbType.Int32).Value = Convert.ToInt32(txtHallID.Text.Trim());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                lblMessage.Text = "ShowMovieHall added successfully.";
                ClearFields();
                LoadShowMovieHallData();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = @"
                        UPDATE Show
                        SET ShowDate = :ShowDate,
                            ShowTime = :ShowTime,
                            MovieID = :MovieID,
                            HallID = :HallID
                        WHERE ShowID = :ShowID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":ShowDate", OracleDbType.Varchar2).Value = txtShowDate.Text.Trim();
                        cmd.Parameters.Add(":ShowTime", OracleDbType.Varchar2).Value = txtShowTime.Text.Trim();
                        cmd.Parameters.Add(":MovieID", OracleDbType.Int32).Value = Convert.ToInt32(txtMovieID.Text.Trim());
                        cmd.Parameters.Add(":HallID", OracleDbType.Int32).Value = Convert.ToInt32(txtHallID.Text.Trim());
                        cmd.Parameters.Add(":ShowID", OracleDbType.Int32).Value = Convert.ToInt32(txtShowID.Text.Trim());

                        con.Open();
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                            lblMessage.Text = "ShowMovieHall updated successfully.";
                        else
                            lblMessage.Text = "ShowID not found.";
                    }
                }

                ClearFields();
                LoadShowMovieHallData();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = "DELETE FROM Show WHERE ShowID = :ShowID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":ShowID", OracleDbType.Int32).Value = Convert.ToInt32(txtShowID.Text.Trim());

                        con.Open();
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                            lblMessage.Text = "ShowMovieHall deleted successfully.";
                        else
                            lblMessage.Text = "ShowID not found.";
                    }
                }

                ClearFields();
                LoadShowMovieHallData();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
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
            txtMovieID.Text = "";
            txtHallID.Text = "";
        }

        protected void gvShowMovieHall_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectRow")
            {
                int showId = Convert.ToInt32(e.CommandArgument);

                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = @"
                        SELECT ShowID,
                               ShowDate,
                               ShowTime,
                               MovieID,
                               HallID
                        FROM Show
                        WHERE ShowID = :ShowID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":ShowID", OracleDbType.Int32).Value = showId;
                        con.Open();

                        using (OracleDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtShowID.Text = dr["ShowID"].ToString();
                                txtShowDate.Text = dr["ShowDate"].ToString();
                                txtShowTime.Text = dr["ShowTime"].ToString();
                                txtMovieID.Text = dr["MovieID"].ToString();
                                txtHallID.Text = dr["HallID"].ToString();
                            }
                        }
                    }
                }
            }
        }
    }
}