<%@ Page Title="MovieTheaterCityHallOccupancyPerformer" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MovieTheaterCityHallOccupancyPerformer.aspx.cs" Inherits="MovieTicketingSystem.MovieTheaterCityHallOccupancyPerformer" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .content-wrap {
            padding: 18px 22px 28px 22px;
            background: #eef0f4;
            min-height: 100vh;
        }

        .section-title {
            display: flex;
            align-items: center;
            gap: 10px;
            margin: 10px 0 14px 0;
            font-size: 13px;
            font-weight: 800;
            letter-spacing: 6px;
            color: #1f2a44;
            text-transform: uppercase;
        }

        .section-title::before {
            content: "";
            width: 6px;
            height: 36px;
            border-radius: 10px;
            background: #1f2a44;
            display: inline-block;
        }

        .card-box {
            background: #f7f7f9;
            border-radius: 26px;
            padding: 18px 18px 20px 18px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.05);
            margin-bottom: 18px;
        }

        .form-grid {
            display: grid;
            grid-template-columns: 1fr 1fr 1fr;
            gap: 14px;
            margin-bottom: 12px;
        }

        .field-group {
            display: flex;
            flex-direction: column;
        }

        .field-label {
            font-size: 13px;
            font-weight: 700;
            color: #1f2a44;
            margin-bottom: 7px;
        }

        .form-input,
        .form-select {
            width: 100%;
            height: 46px;
            border: 1px solid #cfd5df;
            border-radius: 22px;
            padding: 0 16px;
            font-size: 13px;
            color: #1f2a44;
            background: #ffffff;
            outline: none;
            box-sizing: border-box;
        }

        .btn-row {
            display: flex;
            gap: 12px;
            margin-top: 6px;
            flex-wrap: wrap;
        }

        .btn-ui {
            min-width: 136px;
            height: 44px;
            border: none;
            border-radius: 18px;
            font-size: 13px;
            font-weight: 800;
            color: #fff;
            cursor: pointer;
            box-shadow: 0 4px 10px rgba(0,0,0,0.08);
        }

        .btn-search {
            background: #76c80f;
        }

        .btn-clear {
            background: linear-gradient(90deg, #8c93ad, #6f7690);
        }

        .table-card {
            background: #f7f7f9;
            border-radius: 26px;
            padding: 14px 14px 8px 14px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.05);
        }

        .grid-wrap {
            overflow-x: auto;
            border-radius: 22px;
        }

        .custom-grid {
            width: 100%;
            border-collapse: separate;
            border-spacing: 0;
            font-size: 13px;
            overflow: hidden;
            border-radius: 22px;
        }

        .custom-grid th {
            background: #27345f;
            color: #ffffff;
            text-align: left;
            padding: 13px 14px;
            font-size: 13px;
            font-weight: 800;
            border-right: 1px solid #364574;
            white-space: nowrap;
        }

        .custom-grid th:last-child {
            border-right: none;
        }

        .custom-grid td {
            background: #f1f2f6;
            color: #1f2a44;
            padding: 12px 14px;
            border-bottom: 1px solid #dde2ea;
            border-right: 1px solid #dde2ea;
            vertical-align: middle;
        }

        .custom-grid tr td:last-child {
            border-right: none;
        }

        .custom-grid tr:last-child td {
            border-bottom: none;
        }

        .empty-row td {
            padding: 16px 14px !important;
            color: #c0392b;
            font-weight: 700;
            background: #f1f2f6;
        }

        @media (max-width: 1100px) {
            .form-grid {
                grid-template-columns: 1fr;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="content-wrap">

        <div class="section-title">MovieTheaterCityHallOccupancyPerformer</div>
        <div class="card-box">
            <div class="form-grid">
                <div class="field-group">
                    <label class="field-label">MovieID</label>
                    <asp:DropDownList ID="ddlMovieID" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlMovieID_SelectedIndexChanged"></asp:DropDownList>
                </div>

                <div class="field-group">
                    <label class="field-label">MovieTitle</label>
                    <asp:TextBox ID="txtMovieTitle" runat="server" CssClass="form-input" ReadOnly="true"></asp:TextBox>
                </div>

                <div class="field-group">
                    <label class="field-label">Top 3 Performer</label>
                    <asp:TextBox ID="txtTop3" runat="server" CssClass="form-input" ReadOnly="true" Text="Top 3 by occupancy percentage"></asp:TextBox>
                </div>
            </div>

            <div class="btn-row">
                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn-ui btn-search" OnClick="btnSearch_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn-ui btn-clear" OnClick="btnClear_Click" />
            </div>
        </div>

        <div class="section-title">MovieTheaterCityHallOccupancyPerformer List</div>
        <div class="table-card">
            <div class="grid-wrap">
                <asp:GridView ID="gvOccupancy" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="custom-grid"
                    EmptyDataText="No occupancy records found for the selected movie."
                    ShowHeaderWhenEmpty="true">
                    <Columns>
                        <asp:BoundField DataField="MovieTitle" HeaderText="MovieTitle" />
                        <asp:BoundField DataField="TheaterName" HeaderText="TheaterName" />
                        <asp:BoundField DataField="CityName" HeaderText="CityName" />
                        <asp:BoundField DataField="HallName" HeaderText="HallName" />
                        <asp:BoundField DataField="HallCapacity" HeaderText="HallCapacity" />
                        <asp:BoundField DataField="PaidTickets" HeaderText="PaidTickets" />
                        <asp:BoundField DataField="OccupancyPercentage" HeaderText="OccupancyPercentage" />
                    </Columns>
                    <EmptyDataRowStyle CssClass="empty-row" />
                </asp:GridView>
            </div>
        </div>

    </div>
</asp:Content>
