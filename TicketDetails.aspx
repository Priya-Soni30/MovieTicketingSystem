<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TicketDetails.aspx.cs" Inherits="MovieTicketingSystem.TicketDetails" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Ticket Details</title>
    <style>
        * {
            box-sizing: border-box;
        }

        html, body {
            margin: 0;
            padding: 0;
            font-family: "Segoe UI", Tahoma, Geneva, Verdana, sans-serif;
            background: #d9dde3;
            color: #1f2937;
            font-size: 13px;
        }

        body {
            overflow-x: hidden;
        }

        .page-container {
            width: 100%;
            min-height: 100vh;
        }

        /* ---------- NAVBAR ---------- */
        .navbar {
            background: #18254a;
            color: white;
            height: 50px;
            display: flex;
            align-items: center;
            padding: 0 14px 0 18px;
        }

        .nav-title {
            font-size: 16px;
            font-weight: 700;
            margin-right: 18px;
            white-space: nowrap;
        }

        .nav-links {
            display: flex;
            align-items: center;
            gap: 12px;
            white-space: nowrap;
            flex-wrap: nowrap;
        }

        .nav-links a {
            color: white;
            text-decoration: none;
            font-size: 12px;
            font-weight: 500;
            padding: 2px 4px;
        }

        .nav-links a:hover {
            text-decoration: underline;
        }

        /* ---------- MAIN ---------- */
        .main-content {
            padding: 10px 18px 14px 18px;
        }

        .section-title {
            display: flex;
            align-items: center;
            gap: 10px;
            margin: 2px 0 8px 0;
        }

        .section-bar {
            width: 7px;
            height: 30px;
            background: #18254a;
            border-radius: 4px;
        }

        .section-text {
            font-size: 13px;
            font-weight: 800;
            letter-spacing: 5px;
            text-transform: uppercase;
            color: #18254a;
        }

        /* ---------- FORM ---------- */
        .form-grid {
            display: grid;
            grid-template-columns: 1fr 1fr 1fr 1fr;
            gap: 8px 12px;
            margin-bottom: 4px;
        }

        .field-group {
            display: flex;
            flex-direction: column;
        }

        .field-group label {
            font-size: 12px;
            font-weight: 700;
            color: #2b3448;
            margin-bottom: 3px;
        }

        .textbox {
            width: 100%;
            height: 36px;
            border: 1px solid #c8cfd8;
            border-radius: 14px;
            background: #f1f3f6;
            padding: 6px 12px;
            font-size: 13px;
            outline: none;
        }

        .textbox:focus {
            border-color: #7c96f4;
            background: #ffffff;
        }

        .button-row {
            display: flex;
            gap: 10px;
            margin-top: 4px;
            margin-bottom: 8px;
        }

        .btn {
            border: none;
            color: white;
            font-size: 13px;
            font-weight: 700;
            height: 34px;
            min-width: 92px;
            border-radius: 13px;
            cursor: pointer;
            padding: 0 14px;
        }

        .btn-add { background: #57c248; }
        .btn-update { background: #6488ee; }
        .btn-delete { background: #f0514b; }
        .btn-clear { background: #7f879a; }

        .message-label {
            display: block;
            margin-top: 0;
            margin-bottom: 6px;
            font-size: 12px;
            font-weight: 600;
            color: #c62828;
            min-height: 16px;
        }

        /* ---------- GRID ---------- */
        .grid-wrapper {
            margin-top: 2px;
        }

        .ticket-grid {
            width: 100%;
            border-collapse: separate;
            border-spacing: 0;
            border-radius: 16px;
            overflow: hidden;
        }

        .ticket-grid th {
            background: #18254a;
            color: white;
            text-align: left;
            padding: 7px 10px;
            font-size: 12px;
            font-weight: 800;
            border-right: 1px solid rgba(255,255,255,0.15);
        }

        .ticket-grid th:last-child {
            border-right: none;
        }

        .ticket-grid td {
            background: #efefef;
            padding: 6px 10px;
            font-size: 12px;
            color: #2d3748;
            border-right: 1px solid #c7ccd3;
            border-bottom: 1px solid #d6dbe1;
        }

        .ticket-grid td:last-child {
            border-right: none;
        }

        .select-link {
            color: #3f73ff;
            font-weight: 700;
            font-size: 12px;
            background: transparent;
            border: none;
            cursor: pointer;
        }

        .select-link:hover {
            text-decoration: underline;
        }

        @media screen and (max-width: 1200px) {
            .form-grid {
                grid-template-columns: 1fr 1fr 1fr;
            }
        }

        @media screen and (max-width: 900px) {
            .form-grid {
                grid-template-columns: 1fr 1fr;
            }
        }

        @media screen and (max-width: 700px) {
            .form-grid {
                grid-template-columns: 1fr;
            }

            .button-row {
                flex-wrap: wrap;
            }

            .navbar {
                height: auto;
                padding: 10px 14px;
                flex-direction: column;
                align-items: flex-start;
                gap: 8px;
            }

            .nav-links {
                flex-wrap: wrap;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="page-container">

            <div class="navbar">
                <div class="nav-title">Movie Ticketing System</div>
                <div class="nav-links">
                    <a href="Dashboard.aspx">Dashboard</a>
                    <a href="UserDetails.aspx">User</a>
                    <a href="TheaterCityDetails.aspx">TheaterCity</a>
                    <a href="ShowDetails.aspx">Show</a>
                    <a href="MovieDetails.aspx">Movie</a>
                    <a href="TicketDetails.aspx">Ticket</a>
                    <a href="MovieGenreDetails.aspx">MovieGenre</a>
                    <a href="ShowMovieHallDetails.aspx">ShowMovieHall</a>
                    <a href="PricingPriceTypeShowDetails.aspx">PricingPriceTypeShow</a>
                </div>
            </div>

            <div class="main-content">
                <div class="section-title">
                    <div class="section-bar"></div>
                    <div class="section-text">Ticket Details</div>
                </div>

                <div class="form-grid">
                    <div class="field-group">
                        <label>TicketID</label>
                        <asp:TextBox ID="txtTicketID" runat="server" CssClass="textbox"></asp:TextBox>
                    </div>

                    <div class="field-group">
                        <label>BookingTime</label>
                        <asp:TextBox ID="txtBookingTime" runat="server" CssClass="textbox" placeholder="YYYY-MM-DD"></asp:TextBox>
                    </div>

                    <div class="field-group">
                        <label>TicketStatus</label>
                        <asp:TextBox ID="txtTicketStatus" runat="server" CssClass="textbox"></asp:TextBox>
                    </div>

                    <div class="field-group">
                        <label>PaymentStatus</label>
                        <asp:TextBox ID="txtPaymentStatus" runat="server" CssClass="textbox"></asp:TextBox>
                    </div>

                    <div class="field-group">
                        <label>ShowID</label>
                        <asp:TextBox ID="txtShowID" runat="server" CssClass="textbox"></asp:TextBox>
                    </div>

                    <div class="field-group">
                        <label>UserID</label>
                        <asp:TextBox ID="txtUserID" runat="server" CssClass="textbox"></asp:TextBox>
                    </div>

                    <div class="field-group">
                        <label>PriceID</label>
                        <asp:TextBox ID="txtPriceID" runat="server" CssClass="textbox"></asp:TextBox>
                    </div>
                </div>

                <div class="button-row">
                    <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="btn btn-add" OnClick="btnAdd_Click" />
                    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-update" OnClick="btnUpdate_Click" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-delete" OnClick="btnDelete_Click" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-clear" OnClick="btnClear_Click" CausesValidation="false" />
                </div>

                <asp:Label ID="lblMessage" runat="server" CssClass="message-label"></asp:Label>

                <div class="section-title">
                    <div class="section-bar"></div>
                    <div class="section-text">Ticket List</div>
                </div>

                <div class="grid-wrapper">
                    <asp:GridView ID="gvTicket" runat="server"
                        AutoGenerateColumns="False"
                        CssClass="ticket-grid"
                        OnRowCommand="gvTicket_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="TicketID" HeaderText="TicketID" />
                            <asp:BoundField DataField="BookingTime" HeaderText="BookingTime" />
                            <asp:BoundField DataField="TicketStatus" HeaderText="TicketStatus" />
                            <asp:BoundField DataField="PaymentStatus" HeaderText="PaymentStatus" />
                            <asp:BoundField DataField="ShowID" HeaderText="ShowID" />
                            <asp:BoundField DataField="UserID" HeaderText="UserID" />
                            <asp:BoundField DataField="PriceID" HeaderText="PriceID" />
                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <asp:Button ID="btnSelect" runat="server"
                                        Text="Select"
                                        CommandName="SelectRow"
                                        CommandArgument='<%# Eval("TicketID") %>'
                                        CssClass="select-link" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

        </div>
    </form>
</body>
</html>
