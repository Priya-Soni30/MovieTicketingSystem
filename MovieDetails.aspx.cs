using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace MovieTicketingSystem
{
    public partial class MovieDetails : Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovieData();
            }
        }

        private void LoadMovieData()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"SELECT MovieID,
                                        MovieTitle,
                                        MovieDuration,
                                        MovieLanguage,
                                        TO_CHAR(MovieReleaseDate, 'YYYY-MM-DD') AS MovieReleaseDate
                                 FROM Movie
                                 ORDER BY MovieID";

                using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvMovie.DataSource = dt;
                    gvMovie.DataBind();
                }
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = @"INSERT INTO Movie
                                     (MovieID, MovieTitle, MovieDuration, MovieLanguage, MovieReleaseDate)
                                     VALUES
                                     (:MovieID, :MovieTitle, :MovieDuration, :MovieLanguage, TO_DATE(:MovieReleaseDate, 'YYYY-MM-DD'))";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":MovieID", OracleDbType.Int32).Value = Convert.ToInt32(txtMovieID.Text.Trim());
                        cmd.Parameters.Add(":MovieTitle", OracleDbType.Varchar2).Value = txtMovieTitle.Text.Trim();
                        cmd.Parameters.Add(":MovieDuration", OracleDbType.Int32).Value = Convert.ToInt32(txtMovieDuration.Text.Trim());
                        cmd.Parameters.Add(":MovieLanguage", OracleDbType.Varchar2).Value = txtMovieLanguage.Text.Trim();
                        cmd.Parameters.Add(":MovieReleaseDate", OracleDbType.Varchar2).Value = txtMovieReleaseDate.Text.Trim();

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                lblMessage.Text = "Movie added successfully.";
                ClearFields();
                gvMovie.PageIndex = 0;
                LoadMovieData();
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
                    string query = @"UPDATE Movie
                                     SET MovieTitle = :MovieTitle,
                                         MovieDuration = :MovieDuration,
                                         MovieLanguage = :MovieLanguage,
                                         MovieReleaseDate = TO_DATE(:MovieReleaseDate, 'YYYY-MM-DD')
                                     WHERE MovieID = :MovieID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":MovieTitle", OracleDbType.Varchar2).Value = txtMovieTitle.Text.Trim();
                        cmd.Parameters.Add(":MovieDuration", OracleDbType.Int32).Value = Convert.ToInt32(txtMovieDuration.Text.Trim());
                        cmd.Parameters.Add(":MovieLanguage", OracleDbType.Varchar2).Value = txtMovieLanguage.Text.Trim();
                        cmd.Parameters.Add(":MovieReleaseDate", OracleDbType.Varchar2).Value = txtMovieReleaseDate.Text.Trim();
                        cmd.Parameters.Add(":MovieID", OracleDbType.Int32).Value = Convert.ToInt32(txtMovieID.Text.Trim());

                        con.Open();
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                            lblMessage.Text = "Movie updated successfully.";
                        else
                            lblMessage.Text = "MovieID not found.";
                    }
                }

                ClearFields();
                LoadMovieData();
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
                    string query = "DELETE FROM Movie WHERE MovieID = :MovieID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":MovieID", OracleDbType.Int32).Value = Convert.ToInt32(txtMovieID.Text.Trim());

                        con.Open();
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                            lblMessage.Text = "Movie deleted successfully.";
                        else
                            lblMessage.Text = "MovieID not found.";
                    }
                }

                ClearFields();

                if (gvMovie.PageIndex > 0 && gvMovie.Rows.Count == 1)
                {
                    gvMovie.PageIndex = gvMovie.PageIndex - 1;
                }

                LoadMovieData();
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
            txtMovieID.Text = "";
            txtMovieTitle.Text = "";
            txtMovieDuration.Text = "";
            txtMovieLanguage.Text = "";
            txtMovieReleaseDate.Text = "";
        }

        protected void gvMovie_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectRow")
            {
                int movieId = Convert.ToInt32(e.CommandArgument);

                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = @"SELECT MovieID,
                                            MovieTitle,
                                            MovieDuration,
                                            MovieLanguage,
                                            TO_CHAR(MovieReleaseDate, 'YYYY-MM-DD') AS MovieReleaseDate
                                     FROM Movie
                                     WHERE MovieID = :MovieID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":MovieID", OracleDbType.Int32).Value = movieId;
                        con.Open();

                        using (OracleDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtMovieID.Text = dr["MovieID"].ToString();
                                txtMovieTitle.Text = dr["MovieTitle"].ToString();
                                txtMovieDuration.Text = dr["MovieDuration"].ToString();
                                txtMovieLanguage.Text = dr["MovieLanguage"].ToString();
                                txtMovieReleaseDate.Text = dr["MovieReleaseDate"].ToString();
                            }
                        }
                    }
                }
            }
        }

        protected void gvMovie_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvMovie.PageIndex = e.NewPageIndex;
            LoadMovieData();
        }
    }
}