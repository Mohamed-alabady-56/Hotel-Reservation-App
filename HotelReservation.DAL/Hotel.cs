using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HotelReservation.DAL
{
    public class Hotel
    {
        public int id { get; set; }
        [Required(ErrorMessage = "Name is Required")]
        [StringLength(30)]
        public string Name { get; set; }
        [Range(1, 5, ErrorMessage = "Rating between 1-5 stars")]
        public int Rating { get; set; }
        public Location Location { get; set; }
        public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();

    }
}
