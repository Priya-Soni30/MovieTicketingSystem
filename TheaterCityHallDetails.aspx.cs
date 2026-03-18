using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace MovieTicketingSystem
{
    public partial class TheaterCityHallDetails : Page
    {
        private readonly string conStr =
            ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCities();
                LoadGrid();
            }
        }

        private void LoadCities()
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = @"SELECT CityID, CityID || ' - ' || TRIM(CityName) AS CityDisplay
                                     FROM City
                                     ORDER BY CityID";

                    using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        ddlCity.DataSource = dt;
                        ddlCity.DataTextField = "CityDisplay";
                        ddlCity.DataValueField = "CityID";
                        ddlCity.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading cities: " + ex.Message;
            }
        }

        private void LoadGrid()
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = @"
                        SELECT 
                            c.CityID || ' - ' || TRIM(c.CityName) AS CityDisplay,
                            t.TheaterID,
                            TRIM(t.TheaterName) AS TheaterName,
                            h.HallID,
                            TRIM(h.HallName) AS HallName,
                            h.HallCapacity
                        FROM Hall h
                        INNER JOIN Theater t ON h.TheaterID = t.TheaterID
                        INNER JOIN City c ON t.CityID = c.CityID
                        ORDER BY h.HallID";

                    using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvTheaterCityHall.DataSource = dt;
                        gvTheaterCityHall.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading records: " + ex.Message;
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
                    OracleTransaction transaction = con.BeginTransaction();

                    try
                    {
                        int cityId = Convert.ToInt32(ddlCity.SelectedValue);
                        int theaterId = Convert.ToInt32(txtTheaterID.Text.Trim());
                        int hallId = Convert.ToInt32(txtHallID.Text.Trim());
                        int hallCapacity = Convert.ToInt32(txtHallCapacity.Text.Trim());
                        string theaterName = txtTheaterName.Text.Trim();
                        string hallName = txtHallName.Text.Trim();

                        string checkHallQuery = "SELECT COUNT(*) FROM Hall WHERE HallID = :HallID";
                        using (OracleCommand checkHallCmd = new OracleCommand(checkHallQuery, con))
                        {
                            checkHallCmd.Transaction = transaction;
                            checkHallCmd.Parameters.Add(":HallID", OracleDbType.Int32).Value = hallId;

                            int hallCount = Convert.ToInt32(checkHallCmd.ExecuteScalar());
                            if (hallCount > 0)
                            {
                                transaction.Rollback();
                                lblMessage.Text = "HallID already exists.";
                                return;
                            }
                        }

                        string checkTheaterQuery = "SELECT COUNT(*) FROM Theater WHERE TheaterID = :TheaterID";
                        using (OracleCommand checkTheaterCmd = new OracleCommand(checkTheaterQuery, con))
                        {
                            checkTheaterCmd.Transaction = transaction;
                            checkTheaterCmd.Parameters.Add(":TheaterID", OracleDbType.Int32).Value = theaterId;

                            int theaterCount = Convert.ToInt32(checkTheaterCmd.ExecuteScalar());

                            if (theaterCount == 0)
                            {
                                string insertTheaterQuery = @"
                                    INSERT INTO Theater (TheaterID, TheaterName, CityID)
                                    VALUES (:TheaterID, :TheaterName, :CityID)";

                                using (OracleCommand insertTheaterCmd = new OracleCommand(insertTheaterQuery, con))
                                {
                                    insertTheaterCmd.Transaction = transaction;
                                    insertTheaterCmd.Parameters.Add(":TheaterID", OracleDbType.Int32).Value = theaterId;
                                    insertTheaterCmd.Parameters.Add(":TheaterName", OracleDbType.Varchar2).Value = theaterName;
                                    insertTheaterCmd.Parameters.Add(":CityID", OracleDbType.Int32).Value = cityId;
                                    insertTheaterCmd.ExecuteNonQuery();
                                }
                            }
                        }

                        string insertHallQuery = @"
                            INSERT INTO Hall (HallID, HallName, HallCapacity, TheaterID)
                            VALUES (:HallID, :HallName, :HallCapacity, :TheaterID)";

                        using (OracleCommand insertHallCmd = new OracleCommand(insertHallQuery, con))
                        {
                            insertHallCmd.Transaction = transaction;
                            insertHallCmd.Parameters.Add(":HallID", OracleDbType.Int32).Value = hallId;
                            insertHallCmd.Parameters.Add(":HallName", OracleDbType.Varchar2).Value = hallName;
                            insertHallCmd.Parameters.Add(":HallCapacity", OracleDbType.Int32).Value = hallCapacity;
                            insertHallCmd.Parameters.Add(":TheaterID", OracleDbType.Int32).Value = theaterId;
                            insertHallCmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        lblMessage.Text = "TheaterCityHall record added successfully.";
                        ClearFields();
                        LoadGrid();
                    }
                    catch (Exception ex1)
                    {
                        transaction.Rollback();
                        lblMessage.Text = "Insert failed: " + ex1.Message;
                    }
                }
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
                    OracleTransaction transaction = con.BeginTransaction();

                    try
                    {
                        int cityId = Convert.ToInt32(ddlCity.SelectedValue);
                        int theaterId = Convert.ToInt32(txtTheaterID.Text.Trim());
                        int hallId = Convert.ToInt32(txtHallID.Text.Trim());
                        int hallCapacity = Convert.ToInt32(txtHallCapacity.Text.Trim());
                        string theaterName = txtTheaterName.Text.Trim();
                        string hallName = txtHallName.Text.Trim();

                        string updateTheaterQuery = @"
                            UPDATE Theater
                            SET TheaterName = :TheaterName,
                                CityID = :CityID
                            WHERE TheaterID = :TheaterID";

                        using (OracleCommand cmdTheater = new OracleCommand(updateTheaterQuery, con))
                        {
                            cmdTheater.Transaction = transaction;
                            cmdTheater.Parameters.Add(":TheaterName", OracleDbType.Varchar2).Value = theaterName;
                            cmdTheater.Parameters.Add(":CityID", OracleDbType.Int32).Value = cityId;
                            cmdTheater.Parameters.Add(":TheaterID", OracleDbType.Int32).Value = theaterId;
                            cmdTheater.ExecuteNonQuery();
                        }

                        string updateHallQuery = @"
                            UPDATE Hall
                            SET HallName = :HallName,
                                HallCapacity = :HallCapacity,
                                TheaterID = :TheaterID
                            WHERE HallID = :HallID";

                        using (OracleCommand cmdHall = new OracleCommand(updateHallQuery, con))
                        {
                            cmdHall.Transaction = transaction;
                            cmdHall.Parameters.Add(":HallName", OracleDbType.Varchar2).Value = hallName;
                            cmdHall.Parameters.Add(":HallCapacity", OracleDbType.Int32).Value = hallCapacity;
                            cmdHall.Parameters.Add(":TheaterID", OracleDbType.Int32).Value = theaterId;
                            cmdHall.Parameters.Add(":HallID", OracleDbType.Int32).Value = hallId;

                            int rows = cmdHall.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                transaction.Commit();
                                lblMessage.Text = "TheaterCityHall record updated successfully.";
                                ClearFields();
                                LoadGrid();
                            }
                            else
                            {
                                transaction.Rollback();
                                lblMessage.Text = "No hall record found for update.";
                            }
                        }
                    }
                    catch (Exception ex1)
                    {
                        transaction.Rollback();
                        lblMessage.Text = "Update failed: " + ex1.Message;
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

        protected void gvTheaterCityHall_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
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

        private void LoadSelectedRecord(int hallId)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string query = @"
                        SELECT 
                            c.CityID,
                            t.TheaterID,
                            TRIM(t.TheaterName) AS TheaterName,
                            h.HallID,
                            TRIM(h.HallName) AS HallName,
                            h.HallCapacity
                        FROM Hall h
                        INNER JOIN Theater t ON h.TheaterID = t.TheaterID
                        INNER JOIN City c ON t.CityID = c.CityID
                        WHERE h.HallID = :HallID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":HallID", OracleDbType.Int32).Value = hallId;

                        using (OracleDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                ddlCity.SelectedValue = dr["CityID"].ToString();
                                txtTheaterID.Text = dr["TheaterID"].ToString();
                                txtTheaterName.Text = dr["TheaterName"].ToString();
                                txtHallID.Text = dr["HallID"].ToString();
                                txtHallName.Text = dr["HallName"].ToString();
                                txtHallCapacity.Text = dr["HallCapacity"].ToString();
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

        private void DeleteSelectedRecord(int hallId)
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
                            WHERE ShowID IN (SELECT ShowID FROM SHOW WHERE HallID = :HallID)";

                        using (OracleCommand cmdTicket = new OracleCommand(deleteTicketQuery, con))
                        {
                            cmdTicket.Transaction = transaction;
                            cmdTicket.Parameters.Add(":HallID", OracleDbType.Int32).Value = hallId;
                            cmdTicket.ExecuteNonQuery();
                        }

                        string deletePricingQuery = @"
                            DELETE FROM Pricing
                            WHERE ShowID IN (SELECT ShowID FROM SHOW WHERE HallID = :HallID)";

                        using (OracleCommand cmdPricing = new OracleCommand(deletePricingQuery, con))
                        {
                            cmdPricing.Transaction = transaction;
                            cmdPricing.Parameters.Add(":HallID", OracleDbType.Int32).Value = hallId;
                            cmdPricing.ExecuteNonQuery();
                        }

                        string deleteShowQuery = "DELETE FROM SHOW WHERE HallID = :HallID";
                        using (OracleCommand cmdShow = new OracleCommand(deleteShowQuery, con))
                        {
                            cmdShow.Transaction = transaction;
                            cmdShow.Parameters.Add(":HallID", OracleDbType.Int32).Value = hallId;
                            cmdShow.ExecuteNonQuery();
                        }

                        string deleteHallQuery = "DELETE FROM Hall WHERE HallID = :HallID";
                        using (OracleCommand cmdHall = new OracleCommand(deleteHallQuery, con))
                        {
                            cmdHall.Transaction = transaction;
                            cmdHall.Parameters.Add(":HallID", OracleDbType.Int32).Value = hallId;

                            int rows = cmdHall.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                transaction.Commit();
                                lblMessage.Text = "Hall record deleted successfully.";
                                ClearFields();
                                LoadGrid();
                            }
                            else
                            {
                                transaction.Rollback();
                                lblMessage.Text = "No hall record found for deletion.";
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
            if (ddlCity.SelectedIndex < 0 ||
                string.IsNullOrWhiteSpace(txtTheaterID.Text) ||
                string.IsNullOrWhiteSpace(txtTheaterName.Text) ||
                string.IsNullOrWhiteSpace(txtHallID.Text) ||
                string.IsNullOrWhiteSpace(txtHallName.Text) ||
                string.IsNullOrWhiteSpace(txtHallCapacity.Text))
            {
                lblMessage.Text = "All fields are required.";
                return false;
            }

            if (!int.TryParse(txtTheaterID.Text.Trim(), out _))
            {
                lblMessage.Text = "TheaterID must be numeric.";
                return false;
            }

            if (!int.TryParse(txtHallID.Text.Trim(), out _))
            {
                lblMessage.Text = "HallID must be numeric.";
                return false;
            }

            if (!int.TryParse(txtHallCapacity.Text.Trim(), out _))
            {
                lblMessage.Text = "HallCapacity must be numeric.";
                return false;
            }

            return true;
        }

        private void ClearFields()
        {
            if (ddlCity.Items.Count > 0)
                ddlCity.SelectedIndex = 0;

            txtTheaterID.Text = "";
            txtTheaterName.Text = "";
            txtHallID.Text = "";
            txtHallName.Text = "";
            txtHallCapacity.Text = "";
        }
    }
}