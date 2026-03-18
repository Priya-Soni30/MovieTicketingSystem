using Oracle.ManagedDataAccess.Client;
using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MovieTicketingSystem
{
    public partial class MovieTheaterCityHallOccupancyPerformer : Page
    {
        private readonly string conStr = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovies();
                txtMovieTitle.Text = "";
                txtTop3.Text = "Top 3 by occupancy percentage";
                LoadAllOccupancyPerformers();
            }
        }

        private void LoadMovies()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"
                    SELECT MovieID,
                           MovieID || ' - ' || MovieTitle AS MovieDisplay
                    FROM Movie
                    ORDER BY MovieID";

                using (OracleCommand cmd = new OracleCommand(query, con))
                using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlMovieID.DataSource = dt;
                    ddlMovieID.DataTextField = "MovieDisplay";
                    ddlMovieID.DataValueField = "MovieID";
                    ddlMovieID.DataBind();

                    ddlMovieID.Items.Insert(0, new ListItem("-- Select MovieID --", ""));
                }
            }
        }

        private void LoadSelectedMovieDetails()
        {
            txtMovieTitle.Text = "";

            if (string.IsNullOrWhiteSpace(ddlMovieID.SelectedValue))
                return;

            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"
                    SELECT MovieTitle
                    FROM Movie
                    WHERE MovieID = :MovieID";

                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(":MovieID", OracleDbType.Int32).Value = Convert.ToInt32(ddlMovieID.SelectedValue);

                    con.Open();
                    using (OracleDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtMovieTitle.Text = dr["MovieTitle"].ToString();
                        }
                    }
                }
            }
        }

        private void LoadAllOccupancyPerformers()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"
                    SELECT *
                    FROM
                    (
                        SELECT m.MovieTitle,
                               th.TheaterName,
                               c.CityName,
                               h.HallName,
                               h.HallCapacity,
                               COUNT(t.TicketID) AS PaidTickets,
                               ROUND(COUNT(t.TicketID) * 100 / h.HallCapacity, 2) AS OccupancyPercentage
                        FROM Movie m
                        JOIN ""SHOW"" s ON m.MovieID = s.MovieID
                        JOIN Hall h ON s.HallID = h.HallID
                        JOIN Theater th ON h.TheaterID = th.TheaterID
                        JOIN City c ON th.CityID = c.CityID
                        JOIN Ticket t ON s.ShowID = t.ShowID
                        WHERE t.PaymentStatus = 'PAID'
                        GROUP BY m.MovieTitle, th.TheaterName, c.CityName, h.HallName, h.HallCapacity
                        ORDER BY OccupancyPercentage DESC
                    )
                    WHERE ROWNUM <= 3";

                using (OracleCommand cmd = new OracleCommand(query, con))
                using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvOccupancy.DataSource = dt;
                    gvOccupancy.DataBind();
                }
            }
        }

        private void LoadOccupancyByMovieID()
        {
            if (string.IsNullOrWhiteSpace(ddlMovieID.SelectedValue))
            {
                LoadAllOccupancyPerformers();
                return;
            }

            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"
                    SELECT *
                    FROM
                    (
                        SELECT m.MovieTitle,
                               th.TheaterName,
                               c.CityName,
                               h.HallName,
                               h.HallCapacity,
                               COUNT(t.TicketID) AS PaidTickets,
                               ROUND(COUNT(t.TicketID) * 100 / h.HallCapacity, 2) AS OccupancyPercentage
                        FROM Movie m
                        JOIN ""SHOW"" s ON m.MovieID = s.MovieID
                        JOIN Hall h ON s.HallID = h.HallID
                        JOIN Theater th ON h.TheaterID = th.TheaterID
                        JOIN City c ON th.CityID = c.CityID
                        JOIN Ticket t ON s.ShowID = t.ShowID
                        WHERE m.MovieID = :MovieID
                          AND t.PaymentStatus = 'PAID'
                        GROUP BY m.MovieTitle, th.TheaterName, c.CityName, h.HallName, h.HallCapacity
                        ORDER BY OccupancyPercentage DESC
                    )
                    WHERE ROWNUM <= 3";

                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(":MovieID", OracleDbType.Int32).Value = Convert.ToInt32(ddlMovieID.SelectedValue);

                    using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvOccupancy.DataSource = dt;
                        gvOccupancy.DataBind();
                    }
                }
            }
        }

        protected void ddlMovieID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ddlMovieID.SelectedValue))
            {
                txtMovieTitle.Text = "";
            }
            else
            {
                LoadSelectedMovieDetails();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadSelectedMovieDetails();
            LoadOccupancyByMovieID();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlMovieID.SelectedIndex = 0;
            txtMovieTitle.Text = "";
            txtTop3.Text = "Top 3 by occupancy percentage";
            LoadAllOccupancyPerformers();
        }
    }
}