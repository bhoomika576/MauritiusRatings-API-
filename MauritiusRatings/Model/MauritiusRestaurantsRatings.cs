using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauritiusRatings.Model
{
    public class MauritiusRestaurantsRatings
    {
        public int Id { get; set; }
        public string RestaurantName { get; set; }

        public int Rating { get; set; }

        public string Location { get; set; }

    }
}
