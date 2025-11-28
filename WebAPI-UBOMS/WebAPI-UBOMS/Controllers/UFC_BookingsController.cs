using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace WebAPI_UBOMS.Controllers
{
    public class UFC_BookingsController : ApiController
    {
        public HttpResponseMessage Get()
        {
            string query = @"
                    select bookingId, bookingName from 
                    dbo.UFC_Bookings";
            DataTable table = new DataTable();
            using(var con = new SqlConnection(ConfigurationManager.
                ConnectionStrings["UBOMS"].ConnectionString))
                using(var cmd = new SqlCommand(query,con))
            using(var da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.Text;
                da.Fill(table);
            }
            return Request.CreateResponse(HttpStatusCode.OK, table);
        }
    }
}
