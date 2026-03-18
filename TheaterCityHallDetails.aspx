<%@ Page Title="TheaterCityHall Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TheaterCityHallDetails.aspx.cs" Inherits="MovieTicketingSystem.TheaterCityHallDetails" %>

<asp:Content ID="HeadTheaterCityHall" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        body {
            background: #eef1f6;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            overflow-x: hidden;
        }

        .page-wrap {
            padding: 8px 12px 4px 12px;
        }

        .section-title {
            display: flex;
            align-items: center;
            gap: 8px;
            margin: 2px 0 8px 0;
            font-size: 10px;
            font-weight: 800;
            letter-spacing: 4px;
            color: #27314a;
            text-transform: uppercase;
        }

        .section-title::before {
            content: "";
            width: 5px;
            height: 26px;
            border-radius: 6px;
            background: #27314a;
            display: inline-block;
        }

        .card-box {
            background: #f7f7f9;
            border-radius: 20px;
            padding: 12px 14px 10px 14px;
            margin-bottom: 10px;
            box-shadow: inset 0 0 0 1px rgba(0,0,0,0.03);
        }

        .form-row {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 10px;
            align-items: end;
            margin-bottom: 8px;
        }

        .field-group {
            display: flex;
            flex-direction: column;
        }

        .field-label {
            font-size: 11px;
            font-weight: 700;
            color: #1f273d;
            margin-bottom: 5px;
        }

        .input-box, .dropdown-box {
            width: 100%;
            height: 34px;
            border: 1px solid #d5dbe7;
            border-radius: 14px;
            padding: 0 10px;
            font-size: 12px;
            background: #fff;
            outline: none;
        }

        .input-box:focus, .dropdown-box:focus {
            border-color: #6d87f5;
            box-shadow: 0 0 0 2px rgba(109,135,245,0.10);
        }

        .btn-row {
            display: flex;
            gap: 8px;
            margin-top: 8px;
            flex-wrap: wrap;
        }

        .main-btn {
            min-width: 104px;
            height: 34px;
            border: none;
            border-radius: 13px;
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
            margin-top: 5px;
            font-size: 11px;
            font-weight: 700;
            color: #c0392b;
        }

        .list-card {
            background: linear-gradient(180deg, #f8f9fc 0%, #f4f6fa 100%);
            border-radius: 22px;
            padding: 10px 12px 12px 12px;
            margin-bottom: 6px;
            box-shadow: inset 0 0 0 1px rgba(28, 39, 74, 0.04);
        }

        .grid-wrap {
            overflow: hidden;
            border-radius: 18px;
            box-shadow: 0 4px 14px rgba(32, 42, 74, 0.05);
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
            padding: 9px 10px;
            font-size: 11px;
            font-weight: 800;
            border-right: 1px solid rgba(255,255,255,0.08);
            white-space: nowrap;
        }

        .custom-grid th:first-child {
            border-top-left-radius: 18px;
        }

        .custom-grid th:last-child {
            border-top-right-radius: 18px;
            border-right: none;
        }

        .custom-grid td {
            background: #fbfbfd;
            color: #2c3448;
            padding: 7px 10px;
            font-size: 11px;
            border-top: 1px solid #e6eaf2;
            border-right: 1px solid #e6eaf2;
            vertical-align: middle;
            line-height: 1.15;
        }

        .custom-grid tr:nth-child(even) td {
            background: #f6f8fc;
        }

        .custom-grid td:last-child {
            border-right: none;
        }

        .grid-action-wrap {
            display: flex;
            gap: 6px;
            align-items: center;
            flex-wrap: nowrap;
        }

        .grid-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            min-width: 58px;
            height: 24px;
            border-radius: 8px;
            font-size: 10px;
            font-weight: 800;
            text-decoration: none;
            color: #fff !important;
            border: none;
            cursor: pointer;
            padding: 0 8px;
            transition: 0.2s ease;
            box-shadow: 0 2px 6px rgba(0,0,0,0.07);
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

<asp:Content ID="MainTheaterCityHall" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-wrap">

        <div class="section-title">TheaterCityHall Details</div>

        <div class="card-box">
            <div class="form-row">
                <div class="field-group">
                    <label class="field-label">CityID</label>
                    <asp:DropDownList ID="ddlCity" runat="server" CssClass="dropdown-box"></asp:DropDownList>
                </div>

                <div class="field-group">
                    <label class="field-label">TheaterID</label>
                    <asp:TextBox ID="txtTheaterID" runat="server" CssClass="input-box"></asp:TextBox>
                </div>

                <div class="field-group">
                    <label class="field-label">TheaterName</label>
                    <asp:TextBox ID="txtTheaterName" runat="server" CssClass="input-box"></asp:TextBox>
                </div>
            </div>

            <div class="form-row">
                <div class="field-group">
                    <label class="field-label">HallID</label>
                    <asp:TextBox ID="txtHallID" runat="server" CssClass="input-box"></asp:TextBox>
                </div>

                <div class="field-group">
                    <label class="field-label">HallName</label>
                    <asp:TextBox ID="txtHallName" runat="server" CssClass="input-box"></asp:TextBox>
                </div>

                <div class="field-group">
                    <label class="field-label">HallCapacity</label>
                    <asp:TextBox ID="txtHallCapacity" runat="server" CssClass="input-box"></asp:TextBox>
                </div>
            </div>

            <div class="btn-row">
                <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="main-btn btn-add" OnClick="btnAdd_Click" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="main-btn btn-update" OnClick="btnUpdate_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="main-btn btn-clear" OnClick="btnClear_Click" CausesValidation="false" />
            </div>

            <asp:Label ID="lblMessage" runat="server" CssClass="message-label"></asp:Label>
        </div>

        <div class="section-title">TheaterCityHall List</div>

        <div class="list-card">
            <div class="grid-wrap">
                <asp:GridView ID="gvTheaterCityHall" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="custom-grid"
                    GridLines="None"
                    DataKeyNames="HallID"
                    OnRowCommand="gvTheaterCityHall_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="CityDisplay" HeaderText="City" />
                        <asp:BoundField DataField="TheaterID" HeaderText="TheaterID" />
                        <asp:BoundField DataField="TheaterName" HeaderText="TheaterName" />
                        <asp:BoundField DataField="HallID" HeaderText="HallID" />
                        <asp:BoundField DataField="HallName" HeaderText="HallName" />
                        <asp:BoundField DataField="HallCapacity" HeaderText="HallCapacity" />

                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <div class="grid-action-wrap">
                                    <asp:LinkButton ID="lnkSelect" runat="server"
                                        Text="Select"
                                        CssClass="grid-btn grid-btn-select"
                                        CommandName="SelectRow"
                                        CommandArgument='<%# Eval("HallID") %>'
                                        CausesValidation="false"></asp:LinkButton>

                                    <asp:LinkButton ID="lnkDelete" runat="server"
                                        Text="Delete"
                                        CssClass="grid-btn grid-btn-delete"
                                        CommandName="DeleteRow"
                                        CommandArgument='<%# Eval("HallID") %>'
                                        CausesValidation="false"
                                        OnClientClick="return confirm('Are you sure you want to delete this hall record? Related shows, pricing and tickets will also be removed.');">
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
