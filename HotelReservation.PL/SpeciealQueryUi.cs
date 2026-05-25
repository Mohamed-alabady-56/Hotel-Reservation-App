using HotelReservation.BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelReservation.PL
{
    public static class SpeciealQueryUi
    {
        public static void Display(SpecialServices specialService)
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("====================================================");
                Console.WriteLine("       📊 MANAGEMENT & SPECIAL LINQ REPORTS 📊       ");
                Console.WriteLine("====================================================");
                Console.ResetColor();
                Console.WriteLine("1. VIP Customers (More than 2 Reservations)");
                Console.WriteLine("2. Hotels Ordered By Rating (Descending)");
                Console.WriteLine("3. Total Reservations For Each Hotel");
                Console.WriteLine("4. Highest Revenue Hotel");
                Console.WriteLine("5. Premium Rooms (Price > Average Price)");
                Console.WriteLine("6.Available Rooms Only");
                Console.WriteLine("7. Return to Main Menu");
                Console.WriteLine("----------------------------------------------------");
                Console.Write("Select a report [1-6]: ");

                string choice = Console.ReadLine()?.Trim();
                switch (choice)
                {
                    case "1":
                        HandleVipCustomers(specialService);
                        break;
                    case "2":
                        HandleHotelsByRating(specialService);
                        break;
                    case "3":
                        HandleTotalReservationsForEachHotel(specialService);
                        break;
                    case "4":
                        HandleHighestRevenueHotel(specialService);
                        break;
                    case "5":
                        HandlePremiumRooms(specialService);
                        break;
                    case "6":
                        HandleViewAvailableRooms(specialService);
                        break;
                    case "7":
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\n[Error] Invalid option! Press any key to try again...");
                        Console.ResetColor();
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void HandleVipCustomers(SpecialServices specialService)
        {
            Console.Clear();
            Console.WriteLine("\n[Process] Fetching VIP customers...");
            var customers = specialService.GetAllCustomersWthMorwThanTwoReservation();

            if (customers == null || customers.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n[Info] No customers have more than 2 reservations yet.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("┌───────┬──────────────────────────────┬──────────────────────────────────┐");
            Console.WriteLine(string.Format("│ {0,-5} │ {1,-28} │ {2,-32} │", "ID", "Customer Name", "Email Address"));
            Console.WriteLine("├───────┼──────────────────────────────┼──────────────────────────────────┤");
            Console.ResetColor();

            foreach (var c in customers)
            {
                // تعديل بسيط ليتناسب مع اسامى الحقول عندك (مثل FullName_First و FullName_last)
                string name = $"{c.FullName.First} {c.FullName.middel} {c.FullName.last}";
                Console.Write("│ ");
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write(string.Format("{0,-5}", c.id));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write(string.Format("{0,-28}", name.Length > 28 ? name.Substring(0, 25) + "..." : name));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write(string.Format("{0,-32}", c.email));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(" │");
            }
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("└───────┴──────────────────────────────┴──────────────────────────────────┘");
            Console.ResetColor();
            Console.ReadKey();
        }

        private static void HandleHotelsByRating(SpecialServices specialService)
        {
            Console.Clear();
            Console.WriteLine("\n[Process] Fetching hotels ordered by rating...");
            var hotels = specialService.GetHotelsOrderedByRating();

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("┌───────┬──────────────────────────────┬──────────────────────┬──────────┐");
            Console.WriteLine(string.Format("│ {0,-5} │ {1,-28} │ {2,-20} │ {3,-8} │", "ID", "Hotel Name", "Location", "Rating"));
            Console.WriteLine("├───────┼──────────────────────────────┼──────────────────────┼──────────┤");
            Console.ResetColor();

            foreach (var h in hotels)
            {
                Console.Write("│ ");
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write(string.Format("{0,-5}", h.id));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write(string.Format("{0,-28}", h.Name));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write(string.Format("{0,-20}", h.Location?.City ?? "N/A"));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write(string.Format("{0,-8}", $"{h.Rating} ⭐"));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(" │");
            }
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("└───────┴──────────────────────────────┴──────────────────────┴──────────┘");
            Console.ResetColor();
            Console.ReadKey();
        }

        private static void HandleTotalReservationsForEachHotel(SpecialServices specialService)
        {
            Console.Clear();
            Console.WriteLine("\n[Process] Fetching total reservations per hotel...");
            var report = specialService.GetTotalReservationsForEachHotel();

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("┌──────────────────────────────────────────┬────────────────────┐");
            Console.WriteLine(string.Format("│ {0,-40} │ {1,-18} │", "Hotel Name", "Total Reservations"));
            Console.WriteLine("├──────────────────────────────────────────┼────────────────────┤");
            Console.ResetColor();

            foreach (var item in report)
            {
                Console.Write("│ ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write(string.Format("{0,-40}", item.HotelName));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write(string.Format("{0,-18}", item.TotalReservations));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(" │");
            }
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("└──────────────────────────────────────────┴────────────────────┘");
            Console.ResetColor();
            Console.ReadKey();
        }

        private static void HandleHighestRevenueHotel(SpecialServices specialService)
        {
            Console.Clear();
            Console.WriteLine("\n[Process] Calculating highest revenue hotel...");
            var result = specialService.GetHighestRevenueHotel();

            Console.WriteLine("\n====================================================");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("       🏆 HIGHEST REVENUE HOTEL REPORT 🏆          ");
            Console.ResetColor();
            Console.WriteLine("====================================================");

            if (result != null)
            {
                Console.WriteLine($"* Hotel Name    : {result.Value.HotelName}");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"* Total Revenue : {result.Value.TotalRevenue:N0} EGP");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("[Info] No financial records or bookings found.");
                Console.ResetColor();
            }
            Console.WriteLine("====================================================");
            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

        private static void HandlePremiumRooms(SpecialServices specialService)
        {
            Console.Clear();
            Console.WriteLine("\n[Process] Fetching premium rooms (Above Average Price)...");
            var rooms = specialService.GetRoomsWithPriceGreaterThanAverage();

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("┌───────┬─────────────┬───────────────┬──────────────────────────────┐");
            Console.WriteLine(string.Format("│ {0,-5} │ {1,-11} │ {2,-13} │ {3,-28} │", "ID", "Room Num", "Price / Night", "Hotel Branch"));
            Console.WriteLine("├───────┼─────────────┼───────────────┼──────────────────────────────┤");
            Console.ResetColor();

            foreach (var r in rooms)
            {
                Console.Write("│ ");
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write(string.Format("{0,-5}", r.id));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write(string.Format("{0,-11}", r.RoomNumber));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(string.Format("{0,-13}", $"{r.Price:N0} EGP"));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write(string.Format("{0,-28}", r.Hotel?.Name ?? "N/A"));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(" │");
            }
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("└───────┴─────────────┴───────────────┴──────────────────────────────┘");
            Console.ResetColor();
            Console.ReadKey();
        }

        private static void HandleViewAvailableRooms(SpecialServices specialService)
        {
            Console.Clear();
            Console.WriteLine("\n[Process] Fetching available rooms with hotel details...");

            // استدعاء الميثود بعد التعديل والـ Include
            var availableRooms = specialService.GetAvailableRooms();

            if (availableRooms == null || availableRooms.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n[Info] Sorry, there are no available rooms in the system right now.");
                Console.ResetColor();
                Console.WriteLine("\nPress any key to return...");
                Console.ReadKey();
                return;
            }

            // رسم الجدول
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("┌───────┬─────────────┬───────────────┬───────────────┬──────────────┬──────────────────────────────┐");
            Console.WriteLine(string.Format("│ {0,-5} │ {1,-11} │ {2,-13} │ {3,-13} │ {4,-12} │ {5,-28} │", "ID", "Room Number", "Capacity", "Price / Night", "Status", "Hotel Branch"));
            Console.WriteLine("├───────┼─────────────┼───────────────┼───────────────┼──────────────┼──────────────────────────────┤");
            Console.ResetColor();

            foreach (var r in availableRooms)
            {
                // 🌟 الحين بما إننا عملنا Include، اسم الأوتيل هيقرأ مباشرة من الـ DB بدون مشاكل
                string hotelName = r.Hotel != null ? r.Hotel.Name : "Unknown Hotel";

                Console.Write("│ ");
                Console.ForegroundColor = ConsoleColor.DarkYellow; // ID الغرفة
                Console.Write(string.Format("{0,-5}", r.id));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.White; // رقم الغرفة
                Console.Write(string.Format("{0,-11}", r.RoomNumber));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.Magenta; // السعة
                Console.Write(string.Format("{0,-13}", r.Capacity));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.Green; // السعر
                Console.Write(string.Format("{0,-13}", $"{r.Price:N0} EGP"));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.Green; // الحالة
                Console.Write(string.Format("{0,-12}", "Available"));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.Cyan; // اسم الفندق الفعلي المجلوب بالـ Include
                Console.Write(string.Format("{0,-28}", hotelName.Length > 28 ? hotelName.Substring(0, 25) + "..." : hotelName));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(" │");
            }

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("└───────┴─────────────┴───────────────┴───────────────┴──────────────┴──────────────────────────────┘");
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($"\n[Summary] Total Available Rooms Found: {availableRooms.Count}\n");
            Console.ResetColor();

            Console.WriteLine("Press any key to return...");
            Console.ReadKey();
        }

    }
}
