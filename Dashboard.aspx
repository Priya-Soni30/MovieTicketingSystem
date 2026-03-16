<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="MovieTicketingSystem.Dashboard" %>

<asp:Content ID="HeadDashboard" ContentPlaceHolderID="HeadContent" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <style>
        .section-title {
            display: flex;
            align-items: center;
            gap: 10px;
            margin: 8px 0 16px 0;
            font-size: 13px;
            font-weight: 800;
            letter-spacing: 2px;
            color: #293244;
            text-transform: uppercase;
        }

        .section-title::before {
            content: "";
            width: 5px;
            height: 28px;
            border-radius: 6px;
            background: #293244;
            display: inline-block;
        }

        .card-grid {
            display: grid;
            grid-template-columns: repeat(4, minmax(0, 1fr));
            gap: 14px;
            margin-bottom: 18px;
        }

        .dash-card {
            border-radius: 12px;
            color: #ffffff;
            padding: 12px 14px 10px 14px;
            min-height: 82px;
            box-shadow: 0 6px 14px rgba(31, 41, 55, 0.08);
            cursor: pointer;
            transition: transform 0.18s ease, box-shadow 0.18s ease;
            text-decoration: none;
            display: block;
        }

        .dash-card:hover {
            transform: translateY(-2px);
            box-shadow: 0 12px 22px rgba(31, 41, 55, 0.14);
        }

        .card-number {
            font-size: 24px;
            line-height: 1;
            font-weight: 800;
            margin-bottom: 10px;
        }

        .card-name {
            font-size: 17px;
            line-height: 1.2;
            margin-bottom: 6px;
        }

        .card-link {
            font-size: 13px;
            opacity: 0.92;
        }

        .movie { background: #e85d5d; }
        .theatercity {
    background: #5d8fe8;
}
        .show { background: #71cb59; }
        .ticket { background: #efa21a; }
        .user { background: #cf5a9a; }
        .moviegenre { background: #ae7b3f; }
        .showhall { background: #9b7bec; }
        .pricingreport { background: #6bcfa9; }

        .viz-grid {
            display: grid;
            grid-template-columns: 1.65fr 1fr;
            gap: 18px;
        }

        .viz-card {
            background: #f5f5f5;
            border-radius: 14px;
            box-shadow: 0 8px 18px rgba(31, 41, 55, 0.08);
            padding: 16px;
        }

        .viz-heading {
            font-size: 13px;
            font-weight: 800;
            letter-spacing: 1.5px;
            color: #6b7280;
            text-transform: uppercase;
            margin-bottom: 14px;
        }

        .canvas-wrap {
            background: #f0f0f0;
            border: 1px solid #e2e6ea;
            border-radius: 10px;
            padding: 12px;
            height: 250px;
        }

        .canvas-wrap canvas {
            width: 100% !important;
            height: 100% !important;
        }

        @media (max-width: 1200px) {
            .card-grid {
                grid-template-columns: repeat(2, 1fr);
            }

            .viz-grid {
                grid-template-columns: 1fr;
            }
        }

        @media (max-width: 700px) {
            .card-grid {
                grid-template-columns: 1fr;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="MainDashboard" ContentPlaceHolderID="MainContent" runat="server">

    <div class="section-title">Overview</div>

  <div class="card-grid">
    <a class="dash-card movie" href="MovieDetails.aspx">
        <div class="card-number">10</div>
        <div class="card-name">Movie</div>
        <div class="card-link">View Details →</div>
    </a>

    <a class="dash-card theatercity" href="TheaterCityDetails.aspx">
        <div class="card-number">10</div>
        <div class="card-name">TheaterCity</div>
        <div class="card-link">View Details →</div>
    </a>

    <a class="dash-card show" href="ShowDetails.aspx">
        <div class="card-number">6</div>
        <div class="card-name">Show</div>
        <div class="card-link">View Details →</div>
    </a>

    <a class="dash-card ticket" href="TicketDetails.aspx">
        <div class="card-number">10</div>
        <div class="card-name">Ticket</div>
        <div class="card-link">View Details →</div>
    </a>

    <a class="dash-card user" href="UserDetails.aspx">
        <div class="card-number">10</div>
        <div class="card-name">User</div>
        <div class="card-link">View Details →</div>
    </a>

    <a class="dash-card moviegenre" href="MovieGenreDetails.aspx">
        <div class="card-number">10</div>
        <div class="card-name">MovieGenre</div>
        <div class="card-link">Open Report →</div>
    </a>

    <a class="dash-card showhall" href="ShowMovieHallDetails.aspx">
        <div class="card-number">6</div>
        <div class="card-name">ShowMovieHall</div>
        <div class="card-link">Open Report →</div>
    </a>

    <a class="dash-card pricingreport" href="PricingPriceTypeShowDetails.aspx">
        <div class="card-number">6</div>
        <div class="card-name">PricingPriceTypeShow</div>
        <div class="card-link">Open Report →</div>
    </a>
</div>

    <div class="section-title">Data Visualization</div>

    <div class="viz-grid">
        <div class="viz-card">
            <div class="viz-heading">Tickets Per Movie</div>
            <div class="canvas-wrap">
                <canvas id="barChart"></canvas>
            </div>
        </div>

        <div class="viz-card">
            <div class="viz-heading">Shows Per Theater</div>
            <div class="canvas-wrap">
                <canvas id="donutChart"></canvas>
            </div>
        </div>
    </div>

    <script>
        const barCtx = document.getElementById('barChart');
        new Chart(barCtx, {
            type: 'bar',
            data: {
                labels: ['Avatar 2', 'Jawan', 'Interstellar', '3 Idiots', 'Parasite', 'Titanic'],
                datasets: [{
                    data: [12, 10, 8, 9, 7, 11],
                    backgroundColor: [
                        '#e57373',
                        '#6d98e3',
                        '#7acb62',
                        '#ebb136',
                        '#d678a8',
                        '#9e80e5'
                    ],
                    borderRadius: 6,
                    borderSkipped: false
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: { display: false }
                },
                scales: {
                    x: {
                        grid: { display: false },
                        ticks: { color: '#666', font: { size: 11 } }
                    },
                    y: {
                        beginAtZero: true,
                        suggestedMax: 12,
                        ticks: { stepSize: 2, color: '#666', font: { size: 11 } },
                        grid: { color: '#dfe4ea' }
                    }
                }
            }
        });

        const donutCtx = document.getElementById('donutChart');
        new Chart(donutCtx, {
            type: 'doughnut',
            data: {
                labels: ['QFX Civil Mall', 'QFX Labim Mall', 'Big Movies', 'FCube Cinemas', 'BSR Movies'],
                datasets: [{
                    data: [28, 18, 16, 24, 14],
                    backgroundColor: [
                        '#6fa0f4',
                        '#f07b7b',
                        '#77c85b',
                        '#9c7aea',
                        '#ebb234'
                    ],
                    borderWidth: 0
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
                            boxWidth: 14,
                            color: '#666',
                            font: { size: 10 }
                        }
                    }
                }
            }
        });
    </script>

</asp:Content>
