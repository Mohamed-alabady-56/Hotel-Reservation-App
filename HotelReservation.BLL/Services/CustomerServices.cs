using HotelReservation.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.BLL.Services
{
    public class CustomerServices
    {
        private readonly HotelReservationContext context;

        public CustomerServices(HotelReservationContext context)
        {
            this.context = context;
        }

        // CRUD Operations
        // get all customers
        public List<Customer> GetAllCustomers()
        {
            return context.Customers
                          .Include(c => c.PhoneNumbers)
                          .ToList();
        }

        // get customer by id 
        public Customer GetCustomerById(int id)
        {
            return context.Customers.FirstOrDefault(c => c.id == id);
        }

        // add customer
        public void AddCustomer(Customer customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            context.Customers.Add(customer);
            context.SaveChanges();
        }

        // update customer 
        public void UpdateCustomer(Customer customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            context.Customers.Update(customer);
            context.SaveChanges();
        }

        // delete customer


        public void DeleteCustomer(int id)
    {
        // 1. Fetch the customer and include their reservations to know which rooms to free up
        var customer = context.Customers
                              .Include(c => c.Reservations)
                              .FirstOrDefault(c => c.id == id);

        if (customer != null)
        {
            // 2. Loop through the customer's reservations to update room availability
            foreach (var reservation in customer.Reservations)
            {
                var room = context.Rooms.Find(reservation.RoomId);
                if (room != null)
                {
                    // 3. Switch the room back to available
                    // Note: Make sure 'IsAvailable' matches the exact property name in your Room class
                    room.IsAvailable = true;
                }
            }

            // 4. Remove the customer from the context
            // Because EF Core configuration handles dependent relationships,
            // deleting the Customer will automatically trigger a CASCADE DELETE 
            // to wipe out their related Reservations and CustomerPhoneNumbers from the database.
            context.Customers.Remove(customer);

            // 5. Commit all changes (Room updates + Customer/Reservations/Phones deletion) in one atomic transaction
            context.SaveChanges();
        }
    }

    }
}
