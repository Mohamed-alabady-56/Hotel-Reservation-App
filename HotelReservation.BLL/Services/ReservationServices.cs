using HotelReservation.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.BLL.Services
{
    public class ReservationServices
    {
        private readonly HotelReservationContext context;
        public ReservationServices(HotelReservationContext context)
        {
            this.context = context;
        }


        //  Get all Reservtions with id
        public List<Reservation> GetAllReservationsWithDetails()
        {
            return context.Reservations
                          .AsNoTracking()
                          .Include(r => r.Customer)
                          .Include(r => r.Room)
                          .ThenInclude(room => room.Hotel)
                          .ToList();
        }

        // get custom reservation by id with details 
        public Reservation GetReservationWithDetailsById(int id)
        {
            return context.Reservations
                          .AsNoTracking()
                          .Include(r => r.Customer)
                          .Include(r => r.Room)
                             .ThenInclude(room => room.Hotel)
                          .FirstOrDefault(r => r.id == id);
        }

        // Get Reservation By Id
        public Reservation GetReservationById(int id)
        {
            return context.Reservations.FirstOrDefault(r => r.id == id);
        }

        // Add reservation
        public void AddReservation(Reservation reservation)
        {
            if (reservation == null)
                throw new ArgumentNullException(nameof(reservation));

            // getting room details
            var room = context.Rooms.Find(reservation.RoomId);
            if (room == null)
                throw new Exception("Room not found!");
            // check if the room is available 
            if (!room.IsAvailable)
                throw new Exception("Sorry, this room is already booked!");

            // getting number of days of reservation
            int days = reservation.CheckOut.DayNumber - reservation.CheckIn.DayNumber;
            if (days <= 0)
                throw new Exception("CheckOut date must be after CheckIn date!");

            // getting the total price
            reservation.TotalPrice = days * room.Price;

            // Changing the availability in the room table 
            room.IsAvailable = false;

            // adding reservation 
            context.Reservations.Add(reservation);
            context.SaveChanges();
        }

        // delete reservation status
        public void DeleteReservation(int reservationId)
        {
            var reservation = context.Reservations.Find(reservationId);
            if (reservation == null)
                throw new Exception("Reservation not found!");

            // changing the status
            reservation.Status = ReservationStatus.Cancelled; 

            var room = context.Rooms.Find(reservation.RoomId);
            if (room != null)
            {
                room.IsAvailable = true;
            }

            context.SaveChanges();
        }

        // update reservation 
        public void UpdateReservation(Reservation updatedReservation)
        {
            if (updatedReservation == null)
                throw new ArgumentNullException(nameof(updatedReservation));

            // get the old reservation
            var oldReservation = context.Reservations.Find(updatedReservation.id);
            if (oldReservation == null)
                throw new Exception("Reservation is not found");

            // check the avability of the new room
            if (oldReservation.RoomId != updatedReservation.RoomId)
            {
                // get the old room available
                var oldRoom = context.Rooms.Find(oldReservation.RoomId);
                if (oldRoom != null) oldRoom.IsAvailable = true;

                // check the new room and set it unavailable
                var newRoom = context.Rooms.Find(updatedReservation.RoomId);
                if (newRoom == null) throw new Exception("New room is not found");
                if (!newRoom.IsAvailable) throw new Exception("the New room is not available");

                newRoom.IsAvailable = false;
            }

            // calculate the number of days 
            int days = updatedReservation.CheckOut.DayNumber - updatedReservation.CheckIn.DayNumber;
            if (days <= 0)
                throw new Exception("Check out date must be after Check in date");

            // Calculate the total price
            var currentRoom = context.Rooms.Find(updatedReservation.RoomId);
            updatedReservation.TotalPrice = days * currentRoom.Price;

            // Update the old reservation
            oldReservation.RoomId = updatedReservation.RoomId;
            oldReservation.CustomerId = updatedReservation.CustomerId;
            oldReservation.CheckIn = updatedReservation.CheckIn;
            oldReservation.CheckOut = updatedReservation.CheckOut;
            oldReservation.TotalPrice = updatedReservation.TotalPrice;
            oldReservation.Status = updatedReservation.Status;

            // Saving the changes
            context.SaveChanges();
        }


        // Additional Operations 

        // get all reservations for one customer using id 
        public List<Reservation> GetCustomerReservationsWithDetails(int customerId)
        {
            return context.Reservations
                          .AsNoTracking() 
                          .Where(r => r.CustomerId == customerId) 
                          .Include(r => r.Customer) 
                          .Include(r => r.Room)    
                          .ThenInclude(room => room.Hotel) 
                          .ToList(); 
        }

        // get all reservation for one hotel using id
        public List<Reservation> GetHotelReservationsWithDetails(int hotelId)
        {
            return context.Reservations
                          .AsNoTracking() 
                          .Where(r => r.Room.HotelId == hotelId) 
                          .Include(r => r.Customer) 
                          .Include(r => r.Room)    
                          .ThenInclude(room => room.Hotel)
                          .ToList(); 
        }
    }
}
