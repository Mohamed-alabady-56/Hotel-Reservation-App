using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HotelReservation.DAL
{
    public class Reservation
    {
        public int id {  get; set; }
        [Range(100, 10000000)]
        public decimal TotalPrice { get; set; }
        [Required]
        public DateOnly CheckIn {  get; set; }
        [Required]
        public DateOnly CheckOut { get; set; }
        public ReservationStatus Status { get; set; }
        public int RoomId {  get; set; }
        public int CustomerId {  get; set; }
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }
        [ForeignKey("RoomId")]
        public Room Room { get; set; }
    }
}
