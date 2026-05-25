using HotelReservation.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.BLL.Services
{
    public class RoomServices
    {
        private readonly HotelReservationContext context;

        public RoomServices(HotelReservationContext context)
        {
            this.context = context;
        }

        //CRUD Operation
        // get all rooms 
        public List<Room> GetAllRooms()
        {
            return context.Rooms
                          .AsNoTracking()
                          .ToList();
        }

        // get room by id 
        public Room GetRoomById(int id)
        {
            return context.Rooms.FirstOrDefault(r => r.id == id);
        }

        // Add room
        public void AddRoom(Room room)
        {
            if (room == null)
                throw new ArgumentNullException(nameof(room));

            context.Rooms.Add(room);
            context.SaveChanges();
        }

        // Update Room
        public void UpdateRoom(Room room)
        {
            if (room == null)
                throw new ArgumentNullException(nameof(room));

            context.Rooms.Update(room);
            context.SaveChanges();
        }

        // Delete Room
        public void DeleteRoom(int id)
        {
            var room = context.Rooms.Find(id);
            if (room != null)
            {
                context.Rooms.Remove(room);
                context.SaveChanges();
            }
        }

        
        // Additional Operations 
        // get all available rooms
        public List<Room> GetAvailableRooms()
        {
            return context.Rooms
                          .AsNoTracking()
                          .Where(r => r.IsAvailable == true)
                          .ToList(); 
        }

        // get all rooms for specific Hotel 
        public List<Room> GetRoomsByHotel(int hotelId)
        {
            return context.Rooms
                          .AsNoTracking()
                          .Where(r => r.HotelId == hotelId)
                          .ToList();
        }

        // Get rooms with price greater than average room price.
        public List<Room> GetRoomsWithPriceGreaterThanAverage()
        {
            // Calculate the average 
            var averagePrice = context.Rooms.Average(r => r.Price);

            // get all rooms greater than the average 
            return context.Rooms
                          .AsNoTracking()
                          .Where(r => r.Price > averagePrice)
                          .Include(r => r.Hotel) 
                          .ToList();
        }
    }
}
