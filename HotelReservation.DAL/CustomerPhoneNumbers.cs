using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HotelReservation.DAL
{
    public class CustomerPhoneNumbers
    {
        [Required(ErrorMessage = "Phone Number Is Required")]
        [RegularExpression(@"^(\+20|0)?1[0125]\d{8}$|^0[2345689]\d{7,8}$",
        ErrorMessage = "Invalid Egyptian Phone Number")]
        public string phoneNumber { get; set; }
        public int CustomerID { get; set; }

        [ForeignKey("CustomerID")]
        public virtual Customer Customer { get; set; }
    }
}
