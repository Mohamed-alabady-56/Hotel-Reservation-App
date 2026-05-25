using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HotelReservation.DAL
{
    public class Room
    {
        public int id { get; set; }
        [Range(100, 100000, ErrorMessage ="Invalid Price")]
        public decimal Price { get; set; }
        [Required]
        public int RoomNumber { get; set; }
        [Range(1, 6, ErrorMessage ="Capicity Range from 1-6")]
        public int Capacity { get; set; }
        public bool IsAvailable {  get; set; }
        public int HotelId { get; set; }
        [ForeignKey("HotelId")]
        public Hotel Hotel { get; set; }
        public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    }
}
