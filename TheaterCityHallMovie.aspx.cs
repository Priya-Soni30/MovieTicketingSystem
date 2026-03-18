using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MovieTicketingSystem
{
    public partial class TheaterCityHallMovie : Page
    {
        private readonly string conStr = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTheaters();
                txtTheaterName.Text = "";
                txtCityHall.Text = "";
                LoadAllTheaterCityHallMovies();
            }
        }

        private void LoadTheaters()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"
                    SELECT TheaterID,
                           TheaterID || ' - ' || TheaterName AS TheaterDisplay
                    FROM Theater
                    ORDER BY TheaterID";

                using (OracleCommand cmd = new OracleCommand(query, con))
                using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlTheaterID.DataSource = dt;
                    ddlTheaterID.DataTextField = "TheaterDisplay";
                    ddlTheaterID.DataValueField = "TheaterID";
                    ddlTheaterID.DataBind();

                    ddlTheaterID.Items.Insert(0, new ListItem("-- Select TheaterID --", ""));
                }
            }
        }

        private void LoadSelectedTheaterDetails()
        {
            txtTheaterName.Text = "";
            txtCityHall.Text = "";

            if (string.IsNullOrWhiteSpace(ddlTheaterID.SelectedValue))
                return;

            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"
                    SELECT th.TheaterName,
                           c.CityName
                    FROM Theater th
                    JOIN City c ON th.CityID = c.CityID
                    WHERE th.TheaterID = :TheaterID";

                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(":TheaterID", OracleDbType.Int32).Value = Convert.ToInt32(ddlTheaterID.SelectedValue);

                    con.Open();
                    using (OracleDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtTheaterName.Text = dr["TheaterName"].ToString();
                            txtCityHall.Text = dr["CityName"].ToString();
                        }
                    }
                }
            }
        }

        private void LoadAllTheaterCityHallMovies()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"
                    SELECT th.TheaterName,
                           c.CityName,
                           h.HallName,
                           m.MovieTitle,
                           TO_CHAR(s.ShowDate, 'DD-MON-YYYY') AS ShowDate,
                           s.ShowTime
                    FROM Theater th
                    JOIN City c ON th.CityID = c.CityID
                    JOIN Hall h ON th.TheaterID = h.TheaterID
                    JOIN ""SHOW"" s ON h.HallID = s.HallID
                    JOIN Movie m ON s.MovieID = m.MovieID
                    ORDER BY th.TheaterName, s.ShowDate, s.ShowTime";

                using (OracleCommand cmd = new OracleCommand(query, con))
                using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvTheaterCityHallMovie.DataSource = dt;
                    gvTheaterCityHallMovie.DataBind();
                }
            }
        }

        private void LoadTheaterCityHallMoviesByTheaterID()
        {
            if (string.IsNullOrWhiteSpace(ddlTheaterID.SelectedValue))
            {
                LoadAllTheaterCityHallMovies();
                return;
            }

            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"
                    SELECT th.TheaterName,
                           c.CityName,
                           h.HallName,
                           m.MovieTitle,
                           TO_CHAR(s.ShowDate, 'DD-MON-YYYY') AS ShowDate,
                           s.ShowTime
                    FROM Theater th
                    JOIN City c ON th.CityID = c.CityID
                    JOIN Hall h ON th.TheaterID = h.TheaterID
                    JOIN ""SHOW"" s ON h.HallID = s.HallID
                    JOIN Movie m ON s.MovieID = m.MovieID
                    WHERE th.TheaterID = :TheaterID
                    ORDER BY th.TheaterName, s.ShowDate, s.ShowTime";

                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(":TheaterID", OracleDbType.Int32).Value = Convert.ToInt32(ddlTheaterID.SelectedValue);

                    using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvTheaterCityHallMovie.DataSource = dt;
                        gvTheaterCityHallMovie.DataBind();
                    }
                }
            }
        }

        protected void ddlTheaterID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ddlTheaterID.SelectedValue))
            {
                txtTheaterName.Text = "";
                txtCityHall.Text = "";
            }
            else
            {
                LoadSelectedTheaterDetails();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadSelectedTheaterDetails();
            LoadTheaterCityHallMoviesByTheaterID();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlTheaterID.SelectedIndex = 0;
            txtTheaterName.Text = "";
            txtCityHall.Text = "";
            LoadAllTheaterCityHallMovies();
        }
    }
}