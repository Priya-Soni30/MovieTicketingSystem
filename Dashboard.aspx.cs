using System;
using System.Web.UI;

namespace MovieTicketingSystem
{
    public partial class Dashboard : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnUserDetails_Click(object sender, EventArgs e)
        {
            Response.Redirect("UserDetails.aspx");
        }

        protected void btnTheaterCityHall_Click(object sender, EventArgs e)
        {
            Response.Redirect("TheaterCityHallDetails.aspx");
        }

        protected void btnShowtimes_Click(object sender, EventArgs e)
        {
            Response.Redirect("ShowtimesDetails.aspx");
        }

        protected void btnMovieDetails_Click(object sender, EventArgs e)
        {
            Response.Redirect("MovieDetails.aspx");
        }

        protected void btnTicketDetails_Click(object sender, EventArgs e)
        {
            Response.Redirect("TicketDetails.aspx");
        }

        protected void btnUserTicket_Click(object sender, EventArgs e)
        {
            Response.Redirect("UserTicket.aspx");
        }

        protected void btnTheaterMovie_Click(object sender, EventArgs e)
        {
            Response.Redirect("TheaterCityHallMovie.aspx");
        }

        protected void btnOccupancy_Click(object sender, EventArgs e)
        {
            Response.Redirect("MovieTheaterCityHallOccupancyPerformer.aspx");
        }
    }
}