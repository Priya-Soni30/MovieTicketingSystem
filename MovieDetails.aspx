<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MovieDetails.aspx.cs" Inherits="MovieTicketingSystem.MovieDetails" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Movie Details</title>
    <style>
        * {
            box-sizing: border-box;
        }

        body {
            margin: 0;
            font-family: "Segoe UI", Tahoma, Geneva, Verdana, sans-serif;
            background: #d9dde3;
            color: #1f2937;
            font-size: 13px;
        }

        .page-container {
            width: 100%;
            margin: 0;
        }

        /* ---------- NAVBAR ---------- */
       
.navbar {
    background: #18254a;
    color: white;
    height: 50px;              
    display: flex;
    align-items: center;
    padding: 0 16px;           
}

/* Title */
.nav-title {
    font-size: 16px;
    font-weight: 700;
    margin-right: 22px;        
    white-space: nowrap;
}

/* Navigation links container */
.nav-links {
    display: flex;
    align-items: center;
    gap: 16px;                 
    white-space: nowrap;
}

/* Links */
.nav-links a {
    color: white;
    text-decoration: none;
    font-size: 13px;
    font-weight: 500;
    padding: 4px 6px;          /
}

.nav-links a:hover {
    text-decoration: underline;
}

        
        .main-content {
            padding: 18px 28px 10px 28px;
        }

        .section-title {
            display: flex;
            align-items: center;
            gap: 8px;
            margin: 2px 0 10px 0;
        }

        .section-bar {
            width: 7px;
            height: 32px;
            background: #18254a;
            border-radius: 4px;
        }

        .section-text {
            font-size: 13px;
            font-weight: 800;
            letter-spacing: 6px;
            text-transform: uppercase;
            color: #18254a;
        }

        /* ---------- FORM ---------- */
        .form-grid {
            display: grid;
            grid-template-columns: 1fr 1fr 1fr;
            gap: 9px 14px;
            margin-bottom: 6px;
        }

        .field-group {
            display: flex;
            flex-direction: column;
        }

        .field-group label {
            font-size: 12px;
            font-weight: 700;
            color: #2b3448;
            margin-bottom: 4px;
        }

        .textbox {
            width: 100%;
            height: 42px;
            border: 1px solid #c8cfd8;
            border-radius: 16px;
            background: #f1f3f6;
            padding: 7px 14px;
            font-size: 13px;
            outline: none;
        }

        .textbox:focus {
            border-color: #7c96f4;
            background: #ffffff;
        }

        .button-row {
            display: flex;
            gap: 8px;
            margin-top: 4px;
            margin-bottom: 12px;
        }

        .btn {
            border: none;
            color: white;
            font-size: 12px;
            font-weight: 600;
            height: 36px;
            min-width: 90px;
            border-radius: 12px;
            cursor: pointer;
            padding: 0 16px;
        }

        .btn-add {
            background: #57c248;
        }

        .btn-update {
            background: #6488ee;
        }

        .btn-delete {
            background: #f0514b;
        }

        .btn-clear {
            background: #7f879a;
        }

        .message-label {
            display: block;
            margin-top: 2px;
            margin-bottom: 8px;
            font-size: 12px;
            font-weight: 600;
            color: #c62828;
        }

        /* ---------- GRID ---------- */
        .grid-wrapper {
            margin-top: 4px;
        }

        .movie-grid {
            width: 100%;
            border-collapse: separate;
            border-spacing: 0;
            border-radius: 18px;
            overflow: hidden;
        }

        .movie-grid th {
            background: #18254a;
            color: white;
            text-align: left;
            padding: 9px 14px;
            font-size: 12px;
            font-weight: 700;
            border-right: 1px solid rgba(255,255,255,0.15);
        }

        .movie-grid th:last-child {
            border-right: none;
        }

        .movie-grid td {
            background: #efefef;
            padding: 8px 14px;
            font-size: 12px;
            color: #2d3748;
            border-right: 1px solid #c7ccd3;
            border-bottom: 1px solid #d6dbe1;
        }

        .movie-grid td:last-child {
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

        @media screen and (max-width: 1100px) {
            .form-grid {
                grid-template-columns: 1fr 1fr;
            }
        }

        @media screen and (max-width: 768px) {
            .form-grid {
                grid-template-columns: 1fr;
            }

            .button-row {
                flex-wrap: wrap;
            }

            .nav-links {
                gap: 12px;
            }

            .navbar {
                padding: 12px 16px;
                align-items: flex-start;
                flex-direction: column;
                gap: 8px;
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
                    <div class="section-text">Movie Details</div>
                </div>

                <div class="form-grid">
                    <div class="field-group">
                        <label>MovieID</label>
                        <asp:TextBox ID="txtMovieID" runat="server" CssClass="textbox"></asp:TextBox>
                    </div>

                    <div class="field-group">
                        <label>MovieTitle</label>
                        <asp:TextBox ID="txtMovieTitle" runat="server" CssClass="textbox"></asp:TextBox>
                    </div>

                    <div class="field-group">
                        <label>MovieDuration</label>
                        <asp:TextBox ID="txtMovieDuration" runat="server" CssClass="textbox"></asp:TextBox>
                    </div>

                    <div class="field-group">
                        <label>MovieLanguage</label>
                        <asp:TextBox ID="txtMovieLanguage" runat="server" CssClass="textbox"></asp:TextBox>
                    </div>

                    <div class="field-group">
                        <label>MovieReleaseDate</label>
                        <asp:TextBox ID="txtMovieReleaseDate" runat="server" CssClass="textbox" placeholder="YYYY-MM-DD"></asp:TextBox>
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
                    <div class="section-text">Movie List</div>
                </div>

                <div class="grid-wrapper">
                    <asp:GridView ID="gvMovie" runat="server" AutoGenerateColumns="False" CssClass="movie-grid" OnRowCommand="gvMovie_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="MovieID" HeaderText="MovieID" />
                            <asp:BoundField DataField="MovieTitle" HeaderText="MovieTitle" />
                            <asp:BoundField DataField="MovieDuration" HeaderText="MovieDuration" />
                            <asp:BoundField DataField="MovieLanguage" HeaderText="MovieLanguage" />
                            <asp:BoundField DataField="MovieReleaseDate" HeaderText="MovieReleaseDate" />
                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <asp:Button ID="btnSelect" runat="server"
                                        Text="Select"
                                        CommandName="SelectRow"
                                        CommandArgument='<%# Eval("MovieID") %>'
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