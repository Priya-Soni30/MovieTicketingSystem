using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace MovieTicketingSystem
{
    public partial class TicketDetails : Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTicketData();
            }
        }

        private void LoadTicketData()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = @"SELECT TicketID,
                                        TO_CHAR(BookingTime, 'YYYY-MM-DD') AS BookingTime,
                                        TicketStatus,
                                        PaymentStatus,
                                        ShowID,
                                        UserID,
                                        PriceID
                                 FROM Ticket
                                 ORDER BY TicketID";

                using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvTicket.DataSource = dt;
                    gvTicket.DataBind();
                }
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = @"INSERT INTO Ticket
                                     (TicketID, BookingTime, TicketStatus, PaymentStatus, ShowID, UserID, PriceID)
                                     VALUES
                                     (:TicketID, TO_DATE(:BookingTime, 'YYYY-MM-DD'), :TicketStatus, :PaymentStatus, :ShowID, :UserID, :PriceID)";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":TicketID", OracleDbType.Int32).Value = Convert.ToInt32(txtTicketID.Text.Trim());
                        cmd.Parameters.Add(":BookingTime", OracleDbType.Varchar2).Value = txtBookingTime.Text.Trim();
                        cmd.Parameters.Add(":TicketStatus", OracleDbType.Varchar2).Value = txtTicketStatus.Text.Trim();
                        cmd.Parameters.Add(":PaymentStatus", OracleDbType.Varchar2).Value = txtPaymentStatus.Text.Trim();
                        cmd.Parameters.Add(":ShowID", OracleDbType.Int32).Value = Convert.ToInt32(txtShowID.Text.Trim());
                        cmd.Parameters.Add(":UserID", OracleDbType.Int32).Value = Convert.ToInt32(txtUserID.Text.Trim());
                        cmd.Parameters.Add(":PriceID", OracleDbType.Int32).Value = Convert.ToInt32(txtPriceID.Text.Trim());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                lblMessage.Text = "Ticket added successfully.";
                ClearFields();
                LoadTicketData();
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
                    string query = @"UPDATE Ticket
                                     SET BookingTime = TO_DATE(:BookingTime, 'YYYY-MM-DD'),
                                         TicketStatus = :TicketStatus,
                                         PaymentStatus = :PaymentStatus,
                                         ShowID = :ShowID,
                                         UserID = :UserID,
                                         PriceID = :PriceID
                                     WHERE TicketID = :TicketID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":BookingTime", OracleDbType.Varchar2).Value = txtBookingTime.Text.Trim();
                        cmd.Parameters.Add(":TicketStatus", OracleDbType.Varchar2).Value = txtTicketStatus.Text.Trim();
                        cmd.Parameters.Add(":PaymentStatus", OracleDbType.Varchar2).Value = txtPaymentStatus.Text.Trim();
                        cmd.Parameters.Add(":ShowID", OracleDbType.Int32).Value = Convert.ToInt32(txtShowID.Text.Trim());
                        cmd.Parameters.Add(":UserID", OracleDbType.Int32).Value = Convert.ToInt32(txtUserID.Text.Trim());
                        cmd.Parameters.Add(":PriceID", OracleDbType.Int32).Value = Convert.ToInt32(txtPriceID.Text.Trim());
                        cmd.Parameters.Add(":TicketID", OracleDbType.Int32).Value = Convert.ToInt32(txtTicketID.Text.Trim());

                        con.Open();
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                            lblMessage.Text = "Ticket updated successfully.";
                        else
                            lblMessage.Text = "TicketID not found.";
                    }
                }

                ClearFields();
                LoadTicketData();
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
                    string query = "DELETE FROM Ticket WHERE TicketID = :TicketID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":TicketID", OracleDbType.Int32).Value = Convert.ToInt32(txtTicketID.Text.Trim());

                        con.Open();
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                            lblMessage.Text = "Ticket deleted successfully.";
                        else
                            lblMessage.Text = "TicketID not found.";
                    }
                }

                ClearFields();
                LoadTicketData();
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
            txtTicketID.Text = "";
            txtBookingTime.Text = "";
            txtTicketStatus.Text = "";
            txtPaymentStatus.Text = "";
            txtShowID.Text = "";
            txtUserID.Text = "";
            txtPriceID.Text = "";
        }

        protected void gvTicket_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectRow")
            {
                int ticketId = Convert.ToInt32(e.CommandArgument);

                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = @"SELECT TicketID,
                                            TO_CHAR(BookingTime, 'YYYY-MM-DD') AS BookingTime,
                                            TicketStatus,
                                            PaymentStatus,
                                            ShowID,
                                            UserID,
                                            PriceID
                                     FROM Ticket
                                     WHERE TicketID = :TicketID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":TicketID", OracleDbType.Int32).Value = ticketId;
                        con.Open();

                        using (OracleDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtTicketID.Text = dr["TicketID"].ToString();
                                txtBookingTime.Text = dr["BookingTime"].ToString();
                                txtTicketStatus.Text = dr["TicketStatus"].ToString();
                                txtPaymentStatus.Text = dr["PaymentStatus"].ToString();
                                txtShowID.Text = dr["ShowID"].ToString();
                                txtUserID.Text = dr["UserID"].ToString();
                                txtPriceID.Text = dr["PriceID"].ToString();
                            }
                        }
                    }
                }
            }
        }
    }
}