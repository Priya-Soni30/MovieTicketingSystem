using System;
using System.Configuration;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace MovieTicketingSystem
{
    public partial class UserDetails : System.Web.UI.Page
    {
        string conStr = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUsers();
            }
        }

        private void LoadUsers()
        {
            using (OracleConnection con = new OracleConnection(conStr))
            {
                string query = "SELECT UserID, Username, UserAddress FROM \"USER\" ORDER BY UserID";
                using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvUser.DataSource = dt;
                    gvUser.DataBind();
                }
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtUserID.Text.Trim() == "" || txtUsername.Text.Trim() == "" || txtUserAddress.Text.Trim() == "")
            {
                ShowMessage("Please fill all fields.", true);
                return;
            }

            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = "INSERT INTO \"USER\" (UserID, Username, UserAddress) VALUES (:UserID, :Username, :UserAddress)";
                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(":UserID", OracleDbType.Int32).Value = Convert.ToInt32(txtUserID.Text.Trim());
                    cmd.Parameters.Add(":Username", OracleDbType.Varchar2).Value = txtUsername.Text.Trim();
                    cmd.Parameters.Add(":UserAddress", OracleDbType.Varchar2).Value = txtUserAddress.Text.Trim();

                    try
                    {
                        cmd.ExecuteNonQuery();
                        ShowMessage("User added successfully.", false);
                        ClearFields();
                        LoadUsers();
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
            if (txtUserID.Text.Trim() == "" || txtUsername.Text.Trim() == "" || txtUserAddress.Text.Trim() == "")
            {
                ShowMessage("Please fill all fields.", true);
                return;
            }

            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                string query = "UPDATE \"USER\" SET Username = :Username, UserAddress = :UserAddress WHERE UserID = :UserID";
                using (OracleCommand cmd = new OracleCommand(query, con))
                {
                    cmd.Parameters.Add(":Username", OracleDbType.Varchar2).Value = txtUsername.Text.Trim();
                    cmd.Parameters.Add(":UserAddress", OracleDbType.Varchar2).Value = txtUserAddress.Text.Trim();
                    cmd.Parameters.Add(":UserID", OracleDbType.Int32).Value = Convert.ToInt32(txtUserID.Text.Trim());

                    try
                    {
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            ShowMessage("User updated successfully.", false);
                            ClearFields();
                            LoadUsers();
                        }
                        else
                        {
                            ShowMessage("UserID not found.", true);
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
            if (txtUserID.Text.Trim() == "")
            {
                ShowMessage("Please enter UserID.", true);
                return;
            }

            int userId;

            if (!int.TryParse(txtUserID.Text.Trim(), out userId))
            {
                ShowMessage("UserID must be a valid number.", true);
                return;
            }

            using (OracleConnection con = new OracleConnection(conStr))
            {
                con.Open();

                // Step 1: Check whether ticket records exist for this user
                string checkTicketQuery = "SELECT COUNT(*) FROM Ticket WHERE UserID = :UserID";
                using (OracleCommand checkCmd = new OracleCommand(checkTicketQuery, con))
                {
                    checkCmd.Parameters.Add(":UserID", OracleDbType.Int32).Value = userId;

                    int ticketCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (ticketCount > 0)
                    {
                        ShowMessage("Cannot delete this user because related ticket records exist.", true);
                        return;
                    }
                }

                // Step 2: Delete only if no child records exist
                string deleteQuery = "DELETE FROM \"USER\" WHERE UserID = :UserID";
                using (OracleCommand deleteCmd = new OracleCommand(deleteQuery, con))
                {
                    deleteCmd.Parameters.Add(":UserID", OracleDbType.Int32).Value = userId;

                    try
                    {
                        int rows = deleteCmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            ShowMessage("User deleted successfully.", false);
                            ClearFields();
                            LoadUsers();
                        }
                        else
                        {
                            ShowMessage("UserID not found.", true);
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
            txtUserID.Text = "";
            txtUsername.Text = "";
            txtUserAddress.Text = "";
        }

        private void ShowMessage(string message, bool isError)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = isError ? System.Drawing.Color.Red : System.Drawing.Color.Green;
        }

        protected void gvUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtUserID.Text = gvUser.SelectedRow.Cells[0].Text;
            txtUsername.Text = gvUser.SelectedRow.Cells[1].Text;
            txtUserAddress.Text = gvUser.SelectedRow.Cells[2].Text;
        }
    }
}