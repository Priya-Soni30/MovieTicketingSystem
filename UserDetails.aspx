<%@ Page Title="User Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserDetails.aspx.cs" Inherits="MovieTicketingSystem.UserDetails" %>

<asp:Content ID="HeadUser" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
<style>
.form-card,
.grid-card {
    background: rgba(255,255,255,0.72);
    border: 1px solid rgba(15,23,42,0.06);
    border-radius: 14px;
    box-shadow: 0 8px 18px rgba(15, 23, 42, 0.05);
    padding: 8px 12px;
    margin-bottom: 12px;
    backdrop-filter: blur(6px);
}

.section-title {
    display: flex;
    align-items: center;
    gap: 8px;
    margin: 0 0 6px 0;
    font-size: 11px;
    font-weight: 800;
    letter-spacing: 3px;
    color: #243047;
    text-transform: uppercase;
}

.section-title::before {
    content: "";
    width: 5px;
    height: 24px;
    border-radius: 10px;
    background: #243047;
    display: inline-block;
}

.form-grid {
    display: grid;
    grid-template-columns: repeat(3, 1fr);
    gap: 6px;
    margin-bottom: 4px;
}

.form-group label {
    display: block;
    font-size: 11px;
    font-weight: 700;
    color: #344054;
    margin-bottom: 4px;
}

.form-control {
    width: 100%;
    height: 32px;
    border: 1px solid #d8dee8;
    border-radius: 9px;
    padding: 6px 10px;
    font-size: 12px;
    color: #1f2937;
    background: #fbfcfe;
    outline: none;
    transition: all 0.2s ease;
}

.form-control:focus {
    border-color: #7aa2ff;
    background: #ffffff;
    box-shadow: 0 0 0 3px rgba(122, 162, 255, 0.12);
}

.btn-row {
    display: flex;
    gap: 8px;
    flex-wrap: wrap;
    margin-top: 2px;
}

.btn-custom {
    border: none;
    min-width: 82px;
    height: 32px;
    padding: 0 14px;
    border-radius: 9px;
    font-size: 12px;
    font-weight: 700;
    color: #ffffff;
    cursor: pointer;
    transition: transform 0.15s ease, box-shadow 0.15s ease, opacity 0.15s ease;
    box-shadow: 0 6px 14px rgba(15, 23, 42, 0.08);
}

.btn-custom:hover {
    transform: translateY(-1px);
    opacity: 0.96;
}

.btn-add {
    background: linear-gradient(135deg, #34c759, #28a745);
}

.btn-update {
    background: linear-gradient(135deg, #5b8def, #3b82f6);
}

.btn-delete {
    background: linear-gradient(135deg, #ff5a5f, #ef4444);
}

.btn-clear {
    background: linear-gradient(135deg, #7b8190, #6b7280);
}

.message-label {
    display: inline-block;
    margin-top: 8px;
    font-size: 12px;
    font-weight: 700;
}

.grid-wrap {
    overflow-x: auto;
    border-radius: 12px;
}

.custom-grid {
    width: 100%;
    border-collapse: separate;
    border-spacing: 0;
    overflow: hidden;
    background: #ffffff;
    border-radius: 12px;
}

.custom-grid th {
    background: #18233a;
    color: #ffffff;
    padding: 5px 12px;
    text-align: left;
    font-size: 12px;
    font-weight: 700;
    border-right: 1px solid rgba(255,255,255,0.12);
}

.custom-grid th:last-child {
    border-right: none;
}

.custom-grid td {
    padding: 8px 14px;
    font-size: 12px;
    color: #1f2937;
    border-bottom: 1px solid #edf1f5;
}

.custom-grid tr:nth-child(even) td {
    background: #fbfcfe;
}

.custom-grid tr:hover td {
    background: #f3f7ff;
}

.select-link,
.custom-grid a {
    color: #3b82f6;
    text-decoration: none;
    font-weight: 700;
    font-size: 12px;
}

.select-link:hover,
.custom-grid a:hover {
    text-decoration: underline;
}

@media (max-width: 900px) {
    .form-grid {
        grid-template-columns: 1fr;
    }

   .button-row {
    display: flex;
    gap: 10px;
    margin-top: 18px;   
    margin-bottom: 8px;
}

    .btn-custom {
        min-width: 74px;
        height: 34px;
    }
}
</style>
    </style>
</asp:Content>

<asp:Content ID="MainUser" ContentPlaceHolderID="MainContent" runat="server">

    <div class="section-title">User Details</div>

    <div class="form-card">
        <div class="form-grid">
            <div class="form-group">
                <label>UserID</label>
                <asp:TextBox ID="txtUserID" runat="server" CssClass="form-control"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Username</label>
                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>UserAddress</label>
                <asp:TextBox ID="txtUserAddress" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
        </div>

        <div class="btn-row">
            <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="btn-custom btn-add" OnClick="btnAdd_Click" />
            <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn-custom btn-update" OnClick="btnUpdate_Click" />
            <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn-custom btn-delete" OnClick="btnDelete_Click" />
            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn-custom btn-clear" OnClick="btnClear_Click" />
        </div>

        <asp:Label ID="lblMessage" runat="server" CssClass="message-label"></asp:Label>
    </div>

    <div class="grid-card">
        <div class="section-title">User List</div>
        <div class="grid-wrap">
            <asp:GridView ID="gvUser" runat="server" AutoGenerateColumns="False" CssClass="custom-grid" DataKeyNames="UserID" OnSelectedIndexChanged="gvUser_SelectedIndexChanged">
                <Columns>
                    <asp:BoundField DataField="UserID" HeaderText="UserID" />
                    <asp:BoundField DataField="Username" HeaderText="Username" />
                    <asp:BoundField DataField="UserAddress" HeaderText="UserAddress" />
                   <asp:CommandField ShowSelectButton="True" SelectText="Select" HeaderText="Action" />
                </Columns>
            </asp:GridView>
        </div>
    </div>

</asp:Content>
