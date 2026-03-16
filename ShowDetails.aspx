<%@ Page Title="Show Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ShowDetails.aspx.cs" Inherits="MovieTicketingSystem.ShowDetails" %>

<asp:Content ID="HeadShow" ContentPlaceHolderID="HeadContent" runat="server">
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
            grid-template-columns: repeat(5, 1fr);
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
            white-space: nowrap;
        }

        .custom-grid th:last-child {
            border-right: none;
        }

        .custom-grid td {
            padding: 8px 14px;
            font-size: 12px;
            color: #1f2937;
            border-bottom: 1px solid #edf1f5;
            white-space: nowrap;
        }

        .custom-grid tr:nth-child(even) td {
            background: #fbfcfe;
        }

        .custom-grid tr:hover td {
            background: #f3f7ff;
        }

        .custom-grid a {
            color: #3b82f6;
            text-decoration: none;
            font-weight: 700;
            font-size: 12px;
        }

        .custom-grid a:hover {
            text-decoration: underline;
        }

        @media (max-width: 1100px) {
            .form-grid {
                grid-template-columns: repeat(2, 1fr);
            }
        }

        @media (max-width: 700px) {
            .form-grid {
                grid-template-columns: 1fr;
            }

            .btn-custom {
                min-width: 74px;
                height: 34px;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="MainShow" ContentPlaceHolderID="MainContent" runat="server">

    <div class="section-title">Show Details</div>

    <div class="form-card">
        <div class="form-grid">
            <div class="form-group">
                <label>ShowID</label>
                <asp:TextBox ID="txtShowID" runat="server" CssClass="form-control"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>ShowDate</label>
                <asp:TextBox ID="txtShowDate" runat="server" CssClass="form-control" placeholder="DD-MON-YY"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>ShowTime</label>
                <asp:TextBox ID="txtShowTime" runat="server" CssClass="form-control" placeholder="10:00 AM"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Movie</label>
                <asp:DropDownList ID="ddlMovieID" runat="server" CssClass="form-control"></asp:DropDownList>
            </div>

            <div class="form-group">
                <label>Hall</label>
                <asp:DropDownList ID="ddlHallID" runat="server" CssClass="form-control"></asp:DropDownList>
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

   <asp:GridView ID="gvShow" runat="server" AutoGenerateColumns="False" CssClass="custom-grid"
    DataKeyNames="ShowID" OnSelectedIndexChanged="gvShow_SelectedIndexChanged">
    <Columns>
        <asp:BoundField DataField="ShowID" HeaderText="ShowID" />
        <asp:BoundField DataField="ShowDateDisplay" HeaderText="ShowDate" />
        <asp:BoundField DataField="ShowTime" HeaderText="ShowTime" />
        <asp:BoundField DataField="MovieID" HeaderText="MovieID" />
        <asp:BoundField DataField="HallID" HeaderText="HallID" />
        <asp:CommandField ShowSelectButton="True" SelectText="Select" HeaderText="Action" />
    </Columns>
</asp:GridView>
        </div>
    </div>

</asp:Content>