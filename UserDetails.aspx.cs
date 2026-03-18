using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace MovieTicketingSystem
{
    public partial class UserDetails : Page
    {
        private readonly string conStr =
            ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUsers();
            }
        }

        private void LoadUsers()
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    string query = @"SELECT UserID, Username, UserAddress
                                     FROM USERS
                                     ORDER BY UserID";

                    using (OracleDataAdapter da = new OracleDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        gvUsers.DataSource = dt;
                        gvUsers.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading users: " + ex.Message;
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

                    string checkQuery = "SELECT COUNT(*) FROM USERS WHERE UserID = :UserID";
                    using (OracleCommand checkCmd = new OracleCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.Add(":UserID", OracleDbType.Int32).Value = Convert.ToInt32(txtUserID.Text.Trim());
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            lblMessage.Text = "UserID already exists.";
                            return;
                        }
                    }

                    string insertQuery = @"INSERT INTO USERS (UserID, Username, UserAddress)
                                           VALUES (:UserID, :Username, :UserAddress)";

                    using (OracleCommand cmd = new OracleCommand(insertQuery, con))
                    {
                        cmd.Parameters.Add(":UserID", OracleDbType.Int32).Value = Convert.ToInt32(txtUserID.Text.Trim());
                        cmd.Parameters.Add(":Username", OracleDbType.Varchar2).Value = txtUsername.Text.Trim();
                        cmd.Parameters.Add(":UserAddress", OracleDbType.Varchar2).Value = txtUserAddress.Text.Trim();
                        cmd.ExecuteNonQuery();
                    }
                }

                lblMessage.Text = "User added successfully.";
                ClearFields();
                LoadUsers();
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

                    string updateQuery = @"UPDATE USERS
                                           SET Username = :Username,
                                               UserAddress = :UserAddress
                                           WHERE UserID = :UserID";

                    using (OracleCommand cmd = new OracleCommand(updateQuery, con))
                    {
                        cmd.Parameters.Add(":Username", OracleDbType.Varchar2).Value = txtUsername.Text.Trim();
                        cmd.Parameters.Add(":UserAddress", OracleDbType.Varchar2).Value = txtUserAddress.Text.Trim();
                        cmd.Parameters.Add(":UserID", OracleDbType.Int32).Value = Convert.ToInt32(txtUserID.Text.Trim());

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            lblMessage.Text = "User updated successfully.";
                            ClearFields();
                            LoadUsers();
                        }
                        else
                        {
                            lblMessage.Text = "No user found for update.";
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

        protected void gvUsers_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectUser")
            {
                LoadSelectedUser(Convert.ToInt32(e.CommandArgument));
            }
            else if (e.CommandName == "DeleteUser")
            {
                DeleteUserWithChildRows(Convert.ToInt32(e.CommandArgument));
            }
        }

        private void LoadSelectedUser(int userId)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(conStr))
                {
                    con.Open();

                    string query = @"SELECT UserID, Username, UserAddress
                                     FROM USERS
                                     WHERE UserID = :UserID";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(":UserID", OracleDbType.Int32).Value = userId;

                        using (OracleDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                txtUserID.Text = dr["UserID"].ToString();
                                txtUsername.Text = dr["Username"].ToString();
                                txtUserAddress.Text = dr["UserAddress"].ToString();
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

        private void DeleteUserWithChildRows(int userId)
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
                        string deleteTicketQuery = "DELETE FROM Ticket WHERE UserID = :UserID";
                        using (OracleCommand cmdTicket = new OracleCommand(deleteTicketQuery, con))
                        {
                            cmdTicket.Transaction = transaction;
                            cmdTicket.Parameters.Add(":UserID", OracleDbType.Int32).Value = userId;
                            cmdTicket.ExecuteNonQuery();
                        }

                        string deleteUserQuery = "DELETE FROM USERS WHERE UserID = :UserID";
                        using (OracleCommand cmdUser = new OracleCommand(deleteUserQuery, con))
                        {
                            cmdUser.Transaction = transaction;
                            cmdUser.Parameters.Add(":UserID", OracleDbType.Int32).Value = userId;

                            int rows = cmdUser.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                transaction.Commit();
                                lblMessage.Text = "User deleted successfully.";
                                ClearFields();
                                LoadUsers();
                            }
                            else
                            {
                                transaction.Rollback();
                                lblMessage.Text = "No user found for deletion.";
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
            if (string.IsNullOrWhiteSpace(txtUserID.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtUserAddress.Text))
            {
                lblMessage.Text = "All fields are required.";
                return false;
            }

            if (!int.TryParse(txtUserID.Text.Trim(), out _))
            {
                lblMessage.Text = "UserID must be numeric.";
                return false;
            }

            return true;
        }

        private void ClearFields()
        {
            txtUserID.Text = "";
            txtUsername.Text = "";
            txtUserAddress.Text = "";
        }
    }
}