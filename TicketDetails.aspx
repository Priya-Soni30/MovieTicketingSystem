<%@ Page Title="Ticket Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TicketDetails.aspx.cs" Inherits="MovieTicketingSystem.TicketDetails" %>

<asp:Content ID="HeadTicketDetails" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        body {
            background: #eef1f6;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            overflow-x: hidden;
        }

        .page-wrap {
            padding: 7px 11px 4px 11px;
        }

        .section-title {
            display: flex;
            align-items: center;
            gap: 8px;
            margin: 2px 0 7px 0;
            font-size: 10px;
            font-weight: 800;
            letter-spacing: 4px;
            color: #27314a;
            text-transform: uppercase;
        }

        .section-title::before {
            content: "";
            width: 5px;
            height: 24px;
            border-radius: 6px;
            background: #27314a;
            display: inline-block;
        }

        .card-box {
            background: #f7f7f9;
            border-radius: 18px;
            padding: 10px 12px 9px 12px;
            margin-bottom: 9px;
            box-shadow: inset 0 0 0 1px rgba(0,0,0,0.03);
        }

        .form-row {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 9px;
            align-items: end;
            margin-bottom: 7px;
        }

        .field-group {
            display: flex;
            flex-direction: column;
        }

        .field-label {
            font-size: 11px;
            font-weight: 700;
            color: #1f273d;
            margin-bottom: 4px;
        }

        .input-box,
        .dropdown-box {
            width: 100%;
            height: 32px;
            border: 1px solid #d5dbe7;
            border-radius: 13px;
            padding: 0 10px;
            font-size: 12px;
            background: #fff;
            outline: none;
            box-sizing: border-box;
        }

        .input-box:focus,
        .dropdown-box:focus {
            border-color: #6d87f5;
            box-shadow: 0 0 0 2px rgba(109,135,245,0.10);
        }

        .btn-row {
            display: flex;
            gap: 8px;
            margin-top: 6px;
            flex-wrap: wrap;
        }

        .main-btn {
            min-width: 96px;
            height: 32px;
            border: none;
            border-radius: 12px;
            color: #fff;
            font-size: 12px;
            font-weight: 800;
            cursor: pointer;
            transition: 0.2s ease;
            box-shadow: 0 3px 8px rgba(0,0,0,0.07);
        }

        .main-btn:hover {
            transform: translateY(-1px);
            opacity: 0.96;
        }

        .btn-add {
            background: linear-gradient(135deg, #64b52d, #74c928);
        }

        .btn-update {
            background: linear-gradient(135deg, #6f7ff1, #5c78f4);
        }

        .btn-clear {
            background: linear-gradient(135deg, #7b8398, #6c7388);
        }

        .message-label {
            display: block;
            margin-top: 4px;
            font-size: 11px;
            font-weight: 700;
            color: #c0392b;
        }

        .list-card {
            background: linear-gradient(180deg, #f8f9fc 0%, #f4f6fa 100%);
            border-radius: 20px;
            padding: 8px 10px 10px 10px;
            margin-bottom: 5px;
            box-shadow: inset 0 0 0 1px rgba(28, 39, 74, 0.04);
        }

        .grid-wrap {
            overflow: hidden;
            border-radius: 16px;
            box-shadow: 0 4px 12px rgba(32, 42, 74, 0.05);
        }

        .custom-grid {
            width: 100%;
            border-collapse: separate;
            border-spacing: 0;
            table-layout: fixed;
        }

        .custom-grid th {
            background: linear-gradient(135deg, #202a4a, #26345e);
            color: #fff;
            text-align: left;
            padding: 8px 9px;
            font-size: 10px;
            font-weight: 800;
            border-right: 1px solid rgba(255,255,255,0.08);
            white-space: nowrap;
        }

        .custom-grid th:first-child {
            border-top-left-radius: 16px;
        }

        .custom-grid th:last-child {
            border-top-right-radius: 16px;
            border-right: none;
        }

        .custom-grid td {
            background: #fbfbfd;
            color: #2c3448;
            padding: 6px 9px;
            font-size: 10px;
            border-top: 1px solid #e6eaf2;
            border-right: 1px solid #e6eaf2;
            vertical-align: middle;
            line-height: 1.1;
            word-wrap: break-word;
        }

        .custom-grid tr:nth-child(even) td {
            background: #f6f8fc;
        }

        .custom-grid td:last-child {
            border-right: none;
        }

        .grid-action-wrap {
            display: flex;
            gap: 5px;
            align-items: center;
            flex-wrap: nowrap;
        }

        .grid-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            min-width: 54px;
            height: 22px;
            border-radius: 8px;
            font-size: 10px;
            font-weight: 800;
            text-decoration: none;
            color: #fff !important;
            border: none;
            cursor: pointer;
            padding: 0 8px;
            transition: 0.2s ease;
            box-shadow: 0 2px 5px rgba(0,0,0,0.07);
        }

        .grid-btn:hover {
            transform: translateY(-1px);
            opacity: 0.95;
            text-decoration: none;
        }

        .grid-btn-select {
            background: linear-gradient(135deg, #5f79ff, #7c93ff);
        }

        .grid-btn-delete {
            background: linear-gradient(135deg, #df4a4a, #f26767);
        }

        @media (max-width: 1000px) {
            .form-row {
                grid-template-columns: 1fr;
            }

            .grid-action-wrap {
                flex-wrap: wrap;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="MainTicketDetails" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-wrap">

        <div class="section-title">Ticket Details</div>

        <div class="card-box">
            <div class="form-row">
                <div class="field-group">
                    <label class="field-label">TicketID</label>
                    <asp:TextBox ID="txtTicketID" runat="server" CssClass="input-box"></asp:TextBox>
                </div>

                <div class="field-group">
                    <label class="field-label">BookingTime</label>
                    <asp:TextBox ID="txtBookingTime" runat="server" CssClass="input-box" placeholder="20-MAR-2026 06:30 PM"></asp:TextBox>
                </div>

                <div class="field-group">
                    <label class="field-label">TicketStatus</label>
                    <asp:DropDownList ID="ddlTicketStatus" runat="server" CssClass="dropdown-box">
                        <asp:ListItem Text="BOOKED" Value="BOOKED"></asp:ListItem>
                        <asp:ListItem Text="CANCELLED" Value="CANCELLED"></asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>

            <div class="form-row">
                <div class="field-group">
                    <label class="field-label">PaymentStatus</label>
                    <asp:DropDownList ID="ddlPaymentStatus" runat="server" CssClass="dropdown-box">
                        <asp:ListItem Text="PAID" Value="PAID"></asp:ListItem>
                        <asp:ListItem Text="PENDING" Value="PENDING"></asp:ListItem>
                        <asp:ListItem Text="REFUNDED" Value="REFUNDED"></asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="field-group">
                    <label class="field-label">UserID</label>
                    <asp:DropDownList ID="ddlUser" runat="server" CssClass="dropdown-box"></asp:DropDownList>
                </div>

                <div class="field-group">
                    <label class="field-label">ShowID</label>
                    <asp:DropDownList ID="ddlShow" runat="server" CssClass="dropdown-box"></asp:DropDownList>
                </div>
            </div>

            <div class="form-row">
                <div class="field-group">
                    <label class="field-label">PriceID</label>
                    <asp:DropDownList ID="ddlPrice" runat="server" CssClass="dropdown-box"></asp:DropDownList>
                </div>
                <div class="field-group"></div>
                <div class="field-group"></div>
            </div>

            <div class="btn-row">
                <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="main-btn btn-add" OnClick="btnAdd_Click" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="main-btn btn-update" OnClick="btnUpdate_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="main-btn btn-clear" OnClick="btnClear_Click" CausesValidation="false" />
            </div>

            <asp:Label ID="lblMessage" runat="server" CssClass="message-label"></asp:Label>
        </div>

        <div class="section-title">Ticket List</div>

        <div class="list-card">
            <div class="grid-wrap">
                <asp:GridView ID="gvTickets" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="custom-grid"
                    GridLines="None"
                    DataKeyNames="TicketID"
                    OnRowCommand="gvTickets_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="TicketID" HeaderText="TicketID" />
                        <asp:BoundField DataField="BookingTimeText" HeaderText="BookingTime" />
                        <asp:BoundField DataField="TicketStatus" HeaderText="TicketStatus" />
                        <asp:BoundField DataField="PaymentStatus" HeaderText="PaymentStatus" />
                        <asp:BoundField DataField="UserDisplay" HeaderText="User" />
                        <asp:BoundField DataField="ShowDisplay" HeaderText="Show" />
                        <asp:BoundField DataField="PriceDisplay" HeaderText="PriceID" />

                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <div class="grid-action-wrap">
                                    <asp:LinkButton ID="lnkSelect" runat="server"
                                        Text="Select"
                                        CssClass="grid-btn grid-btn-select"
                                        CommandName="SelectRow"
                                        CommandArgument='<%# Eval("TicketID") %>'
                                        CausesValidation="false"></asp:LinkButton>

                                    <asp:LinkButton ID="lnkDelete" runat="server"
                                        Text="Delete"
                                        CssClass="grid-btn grid-btn-delete"
                                        CommandName="DeleteRow"
                                        CommandArgument='<%# Eval("TicketID") %>'
                                        CausesValidation="false"
                                        OnClientClick="return confirm('Are you sure you want to delete this ticket?');">
                                    </asp:LinkButton>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>

    </div>
</asp:Content>