using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace MovieTicketingSystem
{
    public partial class PricingPriceTypeShowDetails : Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadPricingData();
            }
        }

        private void LoadPricingData()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"
                    SELECT p.PriceID,
                           p.TicketPrice,
                           pt.PriceTypeName,
                           pt.DiscountRate,
                           s.ShowID,
                           s.ShowDate,
                           s.ShowTime
                    FROM Pricing p
                    JOIN PriceType pt ON p.PriceTypeID = pt.PriceTypeID
                    JOIN Show s ON p.ShowID = s.ShowID
                    ORDER BY s.ShowID";

                using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvPricing.DataSource = dt;
                    gvPricing.DataBind();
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
                        INSERT INTO Pricing
                        (PriceID, TicketPrice, PriceTypeID, ShowID)
                        VALUES
                        (:PriceID, :TicketPrice, :PriceTypeID, :ShowID)";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":PriceID", OracleDbType.Int32).Value = Convert.ToInt32(txtPriceID.Text.Trim());
                        cmd.Parameters.Add(":TicketPrice", OracleDbType.Int32).Value = Convert.ToInt32(txtTicketPrice.Text.Trim());
                        cmd.Parameters.Add(":PriceTypeID", OracleDbType.Int32).Value = Convert.ToInt32(txtPriceTypeID.Text.Trim());
                        cmd.Parameters.Add(":ShowID", OracleDbType.Int32).Value = Convert.ToInt32(txtShowID.Text.Trim());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                lblMessage.Text = "PricingPriceTypeShow added successfully.";
                ClearFields();
                LoadPricingData();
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
                        UPDATE Pricing
                        SET TicketPrice = :TicketPrice,
                            PriceTypeID = :PriceTypeID,
                            ShowID = :ShowID
                        WHERE PriceID = :PriceID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":TicketPrice", OracleDbType.Int32).Value = Convert.ToInt32(txtTicketPrice.Text.Trim());
                        cmd.Parameters.Add(":PriceTypeID", OracleDbType.Int32).Value = Convert.ToInt32(txtPriceTypeID.Text.Trim());
                        cmd.Parameters.Add(":ShowID", OracleDbType.Int32).Value = Convert.ToInt32(txtShowID.Text.Trim());
                        cmd.Parameters.Add(":PriceID", OracleDbType.Int32).Value = Convert.ToInt32(txtPriceID.Text.Trim());

                        con.Open();
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                            lblMessage.Text = "PricingPriceTypeShow updated successfully.";
                        else
                            lblMessage.Text = "PriceID not found.";
                    }
                }

                ClearFields();
                LoadPricingData();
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
                    string query = "DELETE FROM Pricing WHERE PriceID = :PriceID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":PriceID", OracleDbType.Int32).Value = Convert.ToInt32(txtPriceID.Text.Trim());

                        con.Open();
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                            lblMessage.Text = "PricingPriceTypeShow deleted successfully.";
                        else
                            lblMessage.Text = "PriceID not found.";
                    }
                }

                ClearFields();
                LoadPricingData();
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
            txtPriceID.Text = "";
            txtTicketPrice.Text = "";
            txtPriceTypeID.Text = "";
            txtShowID.Text = "";
        }

        protected void gvPricing_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectRow")
            {
                int priceId = Convert.ToInt32(e.CommandArgument);

                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = @"
                        SELECT PriceID,
                               TicketPrice,
                               PriceTypeID,
                               ShowID
                        FROM Pricing
                        WHERE PriceID = :PriceID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":PriceID", OracleDbType.Int32).Value = priceId;
                        con.Open();

                        using (OracleDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtPriceID.Text = dr["PriceID"].ToString();
                                txtTicketPrice.Text = dr["TicketPrice"].ToString();
                                txtPriceTypeID.Text = dr["PriceTypeID"].ToString();
                                txtShowID.Text = dr["ShowID"].ToString();
                            }
                        }
                    }
                }
            }
        }
    }
}