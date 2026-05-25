using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HotelReservation.DAL
{
    [Owned]
    public class Name
    {
        [Required, StringLength(50)]
        public string First { get; set; }
        [Required, StringLength(50)]
        public string middel {  get; set; }
        [Required, StringLength(50)]
        public string last {  get; set; }
    }
}
