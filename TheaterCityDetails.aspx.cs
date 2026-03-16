using System;
using System.Configuration;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace MovieTicketingSystem
{
    public partial class TheaterCityHallDetails : System.Web.UI.Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCityDropDown();
                LoadTheaters();
            }
        }

        private void LoadCityDropDown()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"
            SELECT 
                CityID,
                CityID || ' - ' || CityName AS CityDisplay
            FROM City
            ORDER BY CityID";

                using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ddlCityID.DataSource = dt;
                    ddlCityID.DataTextField = "CityDisplay";
                    ddlCityID.DataValueField = "CityID";
                    ddlCityID.DataBind();
                }
            }

            ddlCityID.Items.Insert(0, "-- Select City --");
        }

        private void LoadTheaters()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"
                    SELECT 
                        t.TheaterID,
                        t.TheaterName,
                        t.CityID,
                        c.CityName,
                        c.CityPostalCode
                    FROM Theater t
                    JOIN City c ON t.CityID = c.CityID
                    ORDER BY t.TheaterID";

                using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvTheater.DataSource = dt;
                    gvTheater.DataBind();
                }
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtTheaterID.Text.Trim() == "" || txtTheaterName.Text.Trim() == "" || ddlCityID.SelectedIndex == 0)
            {
                ShowMessage("Please fill all fields.", true);
                return;
            }

            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = "INSERT INTO Theater (TheaterID, TheaterName, CityID) VALUES (:TheaterID, :TheaterName, :CityID)";
                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(":TheaterID", OracleDbType.Int32).Value = Convert.ToInt32(txtTheaterID.Text.Trim());
                    cmd.Parameters.Add(":TheaterName", OracleDbType.Varchar2).Value = txtTheaterName.Text.Trim();
                    cmd.Parameters.Add(":CityID", OracleDbType.Int32).Value = Convert.ToInt32(ddlCityID.SelectedValue);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        ShowMessage("TheaterCityHall added successfully.", false);
                        ClearFields();
                        LoadTheaters();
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
            if (txtTheaterID.Text.Trim() == "" || txtTheaterName.Text.Trim() == "" || ddlCityID.SelectedIndex == 0)
            {
                ShowMessage("Please fill all fields.", true);
                return;
            }

            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = "UPDATE Theater SET TheaterName = :TheaterName, CityID = :CityID WHERE TheaterID = :TheaterID";
                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(":TheaterName", OracleDbType.Varchar2).Value = txtTheaterName.Text.Trim();
                    cmd.Parameters.Add(":CityID", OracleDbType.Int32).Value = Convert.ToInt32(ddlCityID.SelectedValue);
                    cmd.Parameters.Add(":TheaterID", OracleDbType.Int32).Value = Convert.ToInt32(txtTheaterID.Text.Trim());

                    try
                    {
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            ShowMessage("TheaterCityHall updated successfully.", false);
                            ClearFields();
                            LoadTheaters();
                        }
                        else
                        {
                            ShowMessage("TheaterID not found.", true);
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
            if (txtTheaterID.Text.Trim() == "")
            {
                ShowMessage("Please enter TheaterID.", true);
                return;
            }

            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = "DELETE FROM Theater WHERE TheaterID = :TheaterID";
                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(":TheaterID", OracleDbType.Int32).Value = Convert.ToInt32(txtTheaterID.Text.Trim());

                    try
                    {
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            ShowMessage("TheaterCityHall deleted successfully.", false);
                            ClearFields();
                            LoadTheaters();
                        }
                        else
                        {
                            ShowMessage("TheaterID not found.", true);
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
            txtTheaterID.Text = "";
            txtTheaterName.Text = "";
            ddlCityID.SelectedIndex = 0;
        }

        private void ShowMessage(string message, bool isError)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = isError ? System.Drawing.Color.Red : System.Drawing.Color.Green;
        }

        protected void gvTheater_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtTheaterID.Text = gvTheater.SelectedRow.Cells[0].Text;
            txtTheaterName.Text = gvTheater.SelectedRow.Cells[1].Text;
            ddlCityID.SelectedValue = gvTheater.SelectedRow.Cells[2].Text;
        }
    }
}