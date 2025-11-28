using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI_UBOMS.Models
{
    public class UFC_Bookings
    {
        public string bookingId { get; set; }
        public string fullName { get; set; }
        public DateTime book_date_time { get; set; }
        public string book_date { get; set; }
        public string time_slot { get; set; }
        public string phone { get; set; }
        public string userId { get; set; }
    }
}