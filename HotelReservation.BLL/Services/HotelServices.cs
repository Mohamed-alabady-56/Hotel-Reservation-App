using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelReservation.DAL;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.BLL.Services
{
    public class HotelServices
    {

        private readonly HotelReservationContext context;

        public HotelServices(HotelReservationContext _context)
        {
            context = _context;
        }

        // CRUD Operations
        // get all hotels 
        public List<Hotel> GetAllHotels()
        {
            return context.Hotels.AsNoTracking().ToList();
        }

        // get eleemnt by id 
        public Hotel GetHotelById(int id)
        {
            return context.Hotels.FirstOrDefault(h => h.id == id);
        }

        // add hotel
        public void AddHotel(Hotel hotel)
        {
            context.Hotels.Add(hotel);
            context.SaveChanges(); 
        }

        // update hotel
        public void UpdateHotel(Hotel hotel)
        {
            context.Hotels.Update(hotel);
            context.SaveChanges();
        }

        // delete hote 
        public void DeleteHotel(int id)
        {
            // 1. بنجيب الفندق وبنسحب معاه الغرف بتاعته من الداتا بيز باستخدام Include
            var hotel = context.Hotels
                               .Include(h => h.Rooms)
                               .FirstOrDefault(h => h.id == id);

            if (hotel != null)
            {
                // 2. بنمسح كل الغرف المربوطة بالفندق ده الأول عشان السيكوال ميزعلش
                if (hotel.Rooms != null && hotel.Rooms.Any())
                {
                    context.Rooms.RemoveRange(hotel.Rooms);
                }

                // 3. دلوقتي نقدر نمسح الفندق نفسه بكل أمان
                context.Hotels.Remove(hotel);

                // 4. سيف كل التغييرات دي في خبطة واحدة للداتا بيز
                context.SaveChanges();
            }
        }


    }
}
