<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="MovieTicketingSystem.Dashboard" %>

<asp:Content ID="HeadDashboard" ContentPlaceHolderID="HeadContent" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>

    <style>
        .dashboard-page {
            min-height: calc(100vh - 95px);
            display: flex;
            flex-direction: column;
            justify-content: flex-start;
        }

        .dash-title {
            display: flex;
            align-items: center;
            gap: 10px;
            margin: 0 0 10px 0;
            font-size: 13px;
            font-weight: 800;
            letter-spacing: 2px;
            color: #232833;
            text-transform: uppercase;
        }

        .dash-title::before {
            content: "";
            width: 5px;
            height: 20px;
            border-radius: 7px;
            background: #232833;
            display: inline-block;
        }

        .simple-grid {
            display: grid;
            grid-template-columns: repeat(4, minmax(0, 1fr));
            gap: 12px;
            margin-bottom: 14px;
        }

        .complex-grid {
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 12px;
            margin-bottom: 14px;
        }

        .form-card {
            border-radius: 14px;
            padding: 14px 16px;
            color: white;
            box-shadow: 0 4px 10px rgba(0,0,0,0.08);
            min-height: 82px;
            display: flex;
            flex-direction: column;
            justify-content: center;
        }

        .form-title {
            font-size: 17px;
            font-weight: 800;
            line-height: 1.2;
            margin-bottom: 6px;
        }

        .form-subtitle {
            font-size: 12px;
            font-weight: 700;
            margin-bottom: 6px;
        }

        .form-link {
            font-size: 12px;
            color: rgba(255,255,255,0.95);
            text-decoration: underline;
        }

        .bg-user { background: linear-gradient(135deg, #d96db5, #c953a0); }
        .bg-theatercityhall { background: linear-gradient(135deg, #6c8cf5, #6582ea); }
        .bg-showtimes { background: linear-gradient(135deg, #8bd14a, #79c33f); }
        .bg-movie { background: linear-gradient(135deg, #df5c59, #d84e4b); }
        .bg-ticket { background: linear-gradient(135deg, #e4a400, #d99800); }

        .bg-userticket { background: linear-gradient(135deg, #8f74ec, #7f62e7); }
        .bg-theatermovie { background: linear-gradient(135deg, #a97a34, #966922); }
        .bg-occupancy { background: linear-gradient(135deg, #93d8b1, #7bc99c); }

        .chart-grid {
            display: grid;
            grid-template-columns: 1.6fr 1fr;
            gap: 12px;
            flex-grow: 1;
        }

        .chart-card {
            background: #f3f3f3;
            border-radius: 14px;
            padding: 12px;
            min-height: 245px;
        }

        .chart-heading {
            font-size: 11px;
            font-weight: 800;
            letter-spacing: 1px;
            color: #6a6a6a;
            margin-bottom: 12px;
            text-transform: uppercase;
        }

        .chart-holder {
            background: #f7f7fb;
            border-radius: 10px;
            height: 180px;
            padding: 8px;
        }

        @media screen and (max-width: 1200px) {
            .simple-grid {
                grid-template-columns: repeat(2, minmax(0, 1fr));
            }

            .complex-grid {
                grid-template-columns: 1fr;
            }

            .chart-grid {
                grid-template-columns: 1fr;
            }
        }

        @media screen and (max-width: 700px) {
            .simple-grid,
            .complex-grid {
                grid-template-columns: 1fr;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="BodyDashboard" ContentPlaceHolderID="MainContent" runat="server">

    <div class="dashboard-page">

        <div class="dash-title">Simple Forms</div>

        <div class="simple-grid">
            <div class="form-card bg-user">
                <div class="form-title">User Details</div>
                <div class="form-subtitle">Basic Form</div>
                <asp:LinkButton ID="lnkUserDetails" runat="server" CssClass="form-link" OnClick="btnUserDetails_Click">View Details →</asp:LinkButton>
            </div>

            <div class="form-card bg-theatercityhall">
                <div class="form-title">TheaterCityHall Details</div>
                <div class="form-subtitle">Basic Form</div>
                <asp:LinkButton ID="lnkTheaterCityHallDetails" runat="server" CssClass="form-link" OnClick="btnTheaterCityHall_Click">View Details →</asp:LinkButton>
            </div>

            <div class="form-card bg-showtimes">
                <div class="form-title">Showtimes Details</div>
                <div class="form-subtitle">Basic Form</div>
                <asp:LinkButton ID="lnkShowtimesDetails" runat="server" CssClass="form-link" OnClick="btnShowtimes_Click">View Details →</asp:LinkButton>
            </div>

            <div class="form-card bg-movie">
                <div class="form-title">Movie Details</div>
                <div class="form-subtitle">Basic Form</div>
                <asp:LinkButton ID="lnkMovieDetails" runat="server" CssClass="form-link" OnClick="btnMovieDetails_Click">View Details →</asp:LinkButton>
            </div>

            <div class="form-card bg-ticket">
                <div class="form-title">Ticket Details</div>
                <div class="form-subtitle">Basic Form</div>
                <asp:LinkButton ID="lnkTicketDetails" runat="server" CssClass="form-link" OnClick="btnTicketDetails_Click">View Details →</asp:LinkButton>
            </div>
        </div>

        <div class="dash-title">Complex Forms</div>

        <div class="complex-grid">
            <div class="form-card bg-userticket">
                <div class="form-title">User Ticket</div>
                <div class="form-subtitle">Complex Form</div>
                <asp:LinkButton ID="lnkUserTicket" runat="server" CssClass="form-link" OnClick="btnUserTicket_Click">View Details →</asp:LinkButton>
            </div>

            <div class="form-card bg-theatermovie">
                <div class="form-title">TheaterCityHallMovie</div>
                <div class="form-subtitle">Complex Form</div>
                <asp:LinkButton ID="lnkTheaterCityHallMovie" runat="server" CssClass="form-link" OnClick="btnTheaterMovie_Click">View Details →</asp:LinkButton>
            </div>

            <div class="form-card bg-occupancy">
                <div class="form-title">MovieTheaterCityHallOccupancyPerformer</div>
                <div class="form-subtitle">Complex Form</div>
                <asp:LinkButton ID="lnkOccupancy" runat="server" CssClass="form-link" OnClick="btnOccupancy_Click">View Details →</asp:LinkButton>
            </div>
        </div>

        <div class="dash-title">Data Visualization</div>

        <div class="chart-grid">
            <div class="chart-card">
                <div class="chart-heading">Tickets Per Movie</div>
                <div class="chart-holder">
                    <canvas id="ticketsChart"></canvas>
                </div>
            </div>

            <div class="chart-card">
                <div class="chart-heading">Shows Per Theater</div>
                <div class="chart-holder">
                    <canvas id="showsChart"></canvas>
                </div>
            </div>
        </div>

    </div>

    <script>
        const ticketsCtx = document.getElementById('ticketsChart');
        new Chart(ticketsCtx, {
            type: 'bar',
            data: {
                labels: ['Avatar 2', 'Jawan', 'Interstellar', '3 Idiots', 'Parasite', 'Titanic'],
                datasets: [{
                    label: 'Tickets',
                    data: [12, 10, 8, 9, 7, 11],
                    backgroundColor: [
                        '#d46a6a',
                        '#7893e7',
                        '#8ccb58',
                        '#dca81e',
                        '#c86ea6',
                        '#987de1'
                    ],
                    borderRadius: 5
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: { display: false }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        ticks: {
                            font: { size: 10 }
                        }
                    },
                    x: {
                        ticks: {
                            font: { size: 10 }
                        }
                    }
                }
            }
        });

        const showsCtx = document.getElementById('showsChart');
        new Chart(showsCtx, {
            type: 'doughnut',
            data: {
                labels: ['QFX Civil Mall', 'QFX Labim Mall', 'Big Movies', 'FCube Cinema', 'BSR Movies'],
                datasets: [{
                    data: [5, 4, 3, 6, 2],
                    backgroundColor: ['#7fa2f0', '#df7676', '#89cf57', '#9b7be7', '#d9a01c']
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                cutout: '58%',
                plugins: {
                    legend: {
                        position: 'bottom',
                        labels: {
                            boxWidth: 12,
                            font: { size: 9 }
                        }
                    }
                }
            }
        });
    </script>

</asp:Content>