using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HotelReservation.DAL
{
    public class Customer
    {
        public Name FullName {  get; set; }
        public int id { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email")]
        [StringLength(150)] 
        public string email {  get; set; }

        public virtual ICollection<CustomerPhoneNumbers> PhoneNumbers { get; set; } = new List<CustomerPhoneNumbers>();

        public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
