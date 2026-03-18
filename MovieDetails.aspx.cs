using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace MovieTicketingSystem
{
    public partial class MovieDetails : Page
    {
        private readonly string conStr =
            ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovies();
            }
        }

        private void LoadMovies()
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = @"
                        SELECT MovieID, TRIM(MovieTitle) AS MovieTitle, MovieDuration
                        FROM Movie
                        ORDER BY MovieID";

                    using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvMovies.DataSource = dt;
                        gvMovies.DataBind();
                    }
                }

                lblMessage.Text = "";
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading movies: " + ex.Message;
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            if (!ValidateInputs())
                return;

            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string checkQuery = "SELECT COUNT(*) FROM Movie WHERE MovieID = :MovieID";
                    using (OracleCommand checkCmd = new OracleCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.Add(":MovieID", OracleDbType.Int32).Value =
                            Convert.ToInt32(txtMovieID.Text.Trim());

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            lblMessage.Text = "MovieID already exists.";
                            return;
                        }
                    }

                    string insertQuery = @"
                        INSERT INTO Movie (MovieID, MovieTitle, MovieDuration)
                        VALUES (:MovieID, :MovieTitle, :MovieDuration)";

                    using (OracleCommand cmd = new OracleCommand(insertQuery, con))
                    {
                        cmd.Parameters.Add(":MovieID", OracleDbType.Int32).Value =
                            Convert.ToInt32(txtMovieID.Text.Trim());

                        cmd.Parameters.Add(":MovieTitle", OracleDbType.Varchar2).Value =
                            txtMovieTitle.Text.Trim();

                        cmd.Parameters.Add(":MovieDuration", OracleDbType.Int32).Value =
                            Convert.ToInt32(txtMovieDuration.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                lblMessage.Text = "Movie added successfully.";
                ClearFields();
                LoadMovies();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Insert failed: " + ex.Message;
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            if (!ValidateInputs())
                return;

            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string updateQuery = @"
                        UPDATE Movie
                        SET MovieTitle = :MovieTitle,
                            MovieDuration = :MovieDuration
                        WHERE MovieID = :MovieID";

                    using (OracleCommand cmd = new OracleCommand(updateQuery, con))
                    {
                        cmd.Parameters.Add(":MovieTitle", OracleDbType.Varchar2).Value =
                            txtMovieTitle.Text.Trim();

                        cmd.Parameters.Add(":MovieDuration", OracleDbType.Int32).Value =
                            Convert.ToInt32(txtMovieDuration.Text.Trim());

                        cmd.Parameters.Add(":MovieID", OracleDbType.Int32).Value =
                            Convert.ToInt32(txtMovieID.Text.Trim());

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            lblMessage.Text = "Movie updated successfully.";
                            ClearFields();
                            LoadMovies();
                        }
                        else
                        {
                            lblMessage.Text = "No movie found for update.";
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

        protected void gvMovies_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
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

        private void LoadSelectedRecord(int movieId)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string query = @"
                        SELECT MovieID, TRIM(MovieTitle) AS MovieTitle, MovieDuration
                        FROM Movie
                        WHERE MovieID = :MovieID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":MovieID", OracleDbType.Int32).Value = movieId;

                        using (OracleDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtMovieID.Text = dr["MovieID"].ToString();
                                txtMovieTitle.Text = dr["MovieTitle"].ToString();
                                txtMovieDuration.Text = dr["MovieDuration"].ToString();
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

        private void DeleteSelectedRecord(int movieId)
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
                        string deleteTicketQuery = @"
                            DELETE FROM Ticket
                            WHERE ShowID IN (SELECT ShowID FROM SHOW WHERE MovieID = :MovieID)";
                        using (OracleCommand cmdTicket = new OracleCommand(deleteTicketQuery, con))
                        {
                            cmdTicket.Transaction = transaction;
                            cmdTicket.Parameters.Add(":MovieID", OracleDbType.Int32).Value = movieId;
                            cmdTicket.ExecuteNonQuery();
                        }

                        string deletePricingQuery = @"
                            DELETE FROM Pricing
                            WHERE ShowID IN (SELECT ShowID FROM SHOW WHERE MovieID = :MovieID)";
                        using (OracleCommand cmdPricing = new OracleCommand(deletePricingQuery, con))
                        {
                            cmdPricing.Transaction = transaction;
                            cmdPricing.Parameters.Add(":MovieID", OracleDbType.Int32).Value = movieId;
                            cmdPricing.ExecuteNonQuery();
                        }

                        string deleteShowQuery = "DELETE FROM SHOW WHERE MovieID = :MovieID";
                        using (OracleCommand cmdShow = new OracleCommand(deleteShowQuery, con))
                        {
                            cmdShow.Transaction = transaction;
                            cmdShow.Parameters.Add(":MovieID", OracleDbType.Int32).Value = movieId;
                            cmdShow.ExecuteNonQuery();
                        }

                        string deleteMovieQuery = "DELETE FROM Movie WHERE MovieID = :MovieID";
                        using (OracleCommand cmdMovie = new OracleCommand(deleteMovieQuery, con))
                        {
                            cmdMovie.Transaction = transaction;
                            cmdMovie.Parameters.Add(":MovieID", OracleDbType.Int32).Value = movieId;

                            int rows = cmdMovie.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                transaction.Commit();
                                lblMessage.Text = "Movie deleted successfully.";
                                ClearFields();
                                LoadMovies();
                            }
                            else
                            {
                                transaction.Rollback();
                                lblMessage.Text = "No movie found for deletion.";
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

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtMovieID.Text) ||
                string.IsNullOrWhiteSpace(txtMovieTitle.Text) ||
                string.IsNullOrWhiteSpace(txtMovieDuration.Text))
            {
                lblMessage.Text = "All fields are required.";
                return false;
            }

            if (!int.TryParse(txtMovieID.Text.Trim(), out _))
            {
                lblMessage.Text = "MovieID must be numeric.";
                return false;
            }

            if (!int.TryParse(txtMovieDuration.Text.Trim(), out _))
            {
                lblMessage.Text = "MovieDuration must be numeric.";
                return false;
            }

            return true;
        }

        private void ClearFields()
        {
            txtMovieID.Text = "";
            txtMovieTitle.Text = "";
            txtMovieDuration.Text = "";
        }
    }
}