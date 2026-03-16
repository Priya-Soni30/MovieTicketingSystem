using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace MovieTicketingSystem
{
    public partial class MovieGenreDetails : Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovieGenreData();
            }
        }

        private void LoadMovieGenreData()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"SELECT m.MovieID,
                                        m.MovieTitle,
                                        g.GenreID,
                                        g.GenreName
                                 FROM Movie m
                                 JOIN MovieGenre mg ON m.MovieID = mg.MovieID
                                 JOIN Genre g ON mg.GenreID = g.GenreID
                                 ORDER BY m.MovieID";

                using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvMovieGenre.DataSource = dt;
                    gvMovieGenre.DataBind();
                }
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = @"INSERT INTO MovieGenre (MovieID, GenreID)
                                     VALUES (:MovieID, :GenreID)";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":MovieID", OracleDbType.Int32).Value = Convert.ToInt32(txtMovieID.Text.Trim());
                        cmd.Parameters.Add(":GenreID", OracleDbType.Int32).Value = Convert.ToInt32(txtGenreID.Text.Trim());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                lblMessage.Text = "MovieGenre added successfully.";
                ClearFields();
                LoadMovieGenreData();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "Update is not practical for composite key table. Delete and add new value instead.";
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = @"DELETE FROM MovieGenre
                                     WHERE MovieID = :MovieID AND GenreID = :GenreID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":MovieID", OracleDbType.Int32).Value = Convert.ToInt32(txtMovieID.Text.Trim());
                        cmd.Parameters.Add(":GenreID", OracleDbType.Int32).Value = Convert.ToInt32(txtGenreID.Text.Trim());

                        con.Open();
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                            lblMessage.Text = "MovieGenre deleted successfully.";
                        else
                            lblMessage.Text = "Record not found.";
                    }
                }

                ClearFields();
                LoadMovieGenreData();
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
            txtGenreID.Text = "";
        }

        protected void gvMovieGenre_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectRow")
            {
                string[] keys = e.CommandArgument.ToString().Split('|');

                if (keys.Length == 2)
                {
                    txtMovieID.Text = keys[0];
                    txtGenreID.Text = keys[1];
                }
            }
        }
    }
}