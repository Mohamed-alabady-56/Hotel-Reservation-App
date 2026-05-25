using HotelReservation.DAL;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelReservation.BLL.Services
{
    public class SpecialServices
    {
        private readonly HotelReservationContext context;

        public SpecialServices(HotelReservationContext context)
        {
            this.context = context;
        }

        // get all customers with more than 2 reservation 
        public List<Customer> GetAllCustomersWthMorwThanTwoReservation()
        {
            // get id of all customers have more than 2 reservations 
            var vipCustomerIds = context.Reservations
                                .GroupBy(r => r.CustomerId)
                                .Where(g => g.Count() > 2)
                                .Select(g => g.Key)
                                .ToList();

            return context.Customers
                  .AsNoTracking()
                  .Where(c => vipCustomerIds.Contains(c.id))
                  .ToList();

        }

        //  get all hotels in one city 
        public List<Hotel> GetHotelsByCity(string city)
        {
            return context.Hotels
                           .Where(h => h.Location.City.ToLower() == city.ToLower())
                           .ToList();
        }

        // get all hotels ordered bt rating deciending 
        public List<Hotel> GetHotelsOrderedByRating()
        {
            return context.Hotels
                           .AsNoTracking().OrderByDescending(h => h.Rating).ToList();
        }

        // get all available rooms
        public List<Room> GetAvailableRooms()
        {
            return context.Rooms
                              .AsNoTracking()         // لأفضل أداء في العرض
                              .Include(r => r.Hotel)  // 👈 السطر ده هو اللي هيجيبلك اسم الأوتيل ويقضي على الـ Unknown!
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

        // Get total reservations for each hotel.
        public List<(string HotelName, int TotalReservations)> GetTotalReservationsForEachHotel()
        {
            return context.Reservations
                          .AsNoTracking()
                          .GroupBy(r => r.Room.Hotel.Name)
                          .Select(group => ValueTuple.Create(
                              group.Key,
                              group.Count()
                          ))
                          .ToList();
        }

        // Get highest revenue hotel.
        public (string HotelName, decimal TotalRevenue)? GetHighestRevenueHotel()
        {
            var result = context.Reservations
                                .AsNoTracking()
                                .GroupBy(r => r.Room.Hotel.Name)
                                .Select(group => new
                                {
                                    HotelName = group.Key,
                                    TotalRevenue = group.Sum(r => r.TotalPrice)
                                })
                                .OrderByDescending(g => g.TotalRevenue)
                                .FirstOrDefault();

            if (result == null)
                return null;

            return (result.HotelName, result.TotalRevenue);
        }


    }
}
