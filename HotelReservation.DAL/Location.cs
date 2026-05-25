using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HotelReservation.DAL
{
    [Owned]
    public class Location
    {
        [Required, StringLength(50)]
        public string Countery {  get; set; }
        [Required, StringLength(50)]
        public string City { get; set; }
        [Required, StringLength(50)]
        public string Street {  get; set; }
    }
}
