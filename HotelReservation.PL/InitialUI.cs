using HotelReservation.BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelReservation.PL
{
    public class InitialUI
    {
        public static void Run(ReservationServices reservationService,
            CustomerServices customerService,
            RoomServices roomService,
            HotelServices hotelService,SpecialServices 
            specialServices)
        {
            bool isRunning = true;
            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("    --- HOTEL RESERVATION SYSTEM ---    ");
                Console.WriteLine("========================================");
                Console.WriteLine("1 - Manage Reservations");
                Console.WriteLine("2 - Manage Customers");
                Console.WriteLine("3 - Manage Rooms");
                Console.WriteLine("4 - Manage Hotels");
                Console.WriteLine("5 - Quick Reports & Analytics");
                Console.WriteLine("6 - Exit Program");
                Console.WriteLine("========================================");
                Console.Write("Select an option (1-6): ");

                if (!int.TryParse(Console.ReadLine(), out int choice)) continue;

                // بناءً على الاختيار بنفتح فانكشن الكلاس المختص فوراً
                switch (choice)
                {
                    case 1: ReservationUi.Display(reservationService,roomService,customerService,hotelService); break;
                    case 2: CustomerUi.Display(customerService); break;
                    case 3: RoomUi.Display(roomService, hotelService); break;
                    case 4: HotelUi.Display(hotelService); break;       
                    case 5: SpeciealQueryUi.Display(specialServices); break;     
                    case 6:
                        isRunning = false;
                        Console.WriteLine("\nThank you for using the system. Goodbye!");
                        break;
                }
            }
        }
    }
}
