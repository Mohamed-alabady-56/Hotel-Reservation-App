using HotelReservation.BLL.Services;
using HotelReservation.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelReservation.PL
{
    public static class ReservationUi
    {
        public static void Display(ReservationServices reservationService, RoomServices roomService, CustomerServices customerService, HotelServices hotelService)
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("====================================================");
                Console.WriteLine("       🏨 RESERVATION MANAGEMENT SYSTEM 🏨        ");
                Console.WriteLine("====================================================");
                Console.ResetColor();
                Console.WriteLine("1. View All Reservations");
                Console.WriteLine("2. View Reservation By ID");
                Console.WriteLine("3. Book New Reservation (Add)");
                Console.WriteLine("4. Update Reservation");
                Console.WriteLine("5. Cancel Reservation (Delete)");
                Console.WriteLine("6. Return to Main Menu");
                Console.WriteLine("----------------------------------------------------");
                Console.Write("Select an option [1-6]: ");

                string choice = Console.ReadLine()?.Trim();
                switch (choice)
                {
                    case "1":
                        HandleViewAllReservations(reservationService);
                        break;
                    case "2":
                        HandleViewReservationById(reservationService);
                        break;
                    case "3":
                        HandleAddReservation(reservationService, roomService, customerService);
                        break;
                    case "4":
                        HandleUpdateReservation(reservationService);
                        break;
                    case "5":
                        HandleDeleteReservation(reservationService, roomService);
                        break;
                    case "6":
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

        private static void HandleViewAllReservations(ReservationServices service)
        {
            Console.Clear();
            Console.WriteLine("\n[Process] Fetching reservations with full details from database...");

            // 🌟 1. استدعاء السيرفيس الجديدة اللي بتجيب كل الداتا متقاطعة وجاهزة
            var reservations = service.GetAllReservationsWithDetails();

            // إذا لم يكن هناك حجوزات
            if (reservations == null || reservations.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n[Info] No reservations registered in the system yet.");
                Console.ResetColor();
                Console.WriteLine("\nPress any key to return...");
                Console.ReadKey();
                return;
            }

            // 🌟 2. رسم الجدول الرئيسي (زودنا عرض عمود الأوتيل عشان يشيل الاسم الجديد)
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("┌───────┬──────────────────────┬─────────────┬─────────────┬─────────────────────┬─────────────────────┬────────────────┬──────────────────────────┐");
            Console.WriteLine(string.Format("│ {0,-5} │ {1,-20} │ {2,-11} │ {3,-11} │ {4,-19} │ {5,-19} │ {6,-14} │ {7,-24} │", "ID", "Customer Name", "Room ID", "Room Num", "Check In", "Check Out", "Total Price", "Hotel Branch"));
            Console.WriteLine("├───────┼──────────────────────┼─────────────┼─────────────┼─────────────────────┼─────────────────────┼────────────────┼──────────────────────────┤");
            Console.ResetColor();

            foreach (var res in reservations)
            {
                // 🌟 3. الداتا كلها بنجيبها مباشرة من الـ Navigation Properties بدون استدعاء سيرفيس تانية!

                // تجميع اسم العميل بالكامل (الأول + الأوسط + الأخير) زي ما هو في الـ DB عندك
                string customerName = res.Customer != null
                    ? $"{res.Customer.FullName.First} {res.Customer.FullName.middel} {res.Customer.FullName.last}"
                    : "Unknown";

                // جلب رقم الغرفة مباشرة
                string roomNum = res.Room != null ? res.Room.RoomNumber.ToString() : "N/A";

                // جلب اسم الفندق والفرع مباشرة (عشان نخلص من Unknown Hotel)
                string hotelName = (res.Room != null && res.Room.Hotel != null)
                    ? res.Room.Hotel.Name
                    : "N/A";

                // 🌟 4. طباعة الداتا في السطور بالفورمات الملون المنظم
                Console.Write("│ ");
                Console.ForegroundColor = ConsoleColor.DarkYellow; // Reservation ID
                Console.Write(string.Format("{0,-5}", res.id));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.White; // Customer Full Name
                Console.Write(string.Format("{0,-20}", customerName.Length > 20 ? customerName.Substring(0, 17) + "..." : customerName));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.Magenta; // Room ID
                Console.Write(string.Format("{0,-11}", res.RoomId));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.Cyan; // Room Number
                Console.Write(string.Format("{0,-11}", roomNum));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.DarkCyan; // Check In DateOnly
                Console.Write(string.Format("{0,-19}", res.CheckIn.ToString("yyyy-MM-dd")));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.DarkCyan; // Check Out DateOnly
                Console.Write(string.Format("{0,-19}", res.CheckOut.ToString("yyyy-MM-dd")));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.Green; // Total Price
                Console.Write(string.Format("{0,-14}", $"{res.TotalPrice:N0} EGP"));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.DarkYellow; // Hotel Branch Name الفندق الفعلي من الـ DB
                Console.Write(string.Format("{0,-24}", hotelName.Length > 24 ? hotelName.Substring(0, 21) + "..." : hotelName));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(" │");
            }

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("└───────┴──────────────────────┴─────────────┴─────────────┴─────────────────────┴─────────────────────┴────────────────┴──────────────────────────┘");
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($"\n[Summary] Total Active Reservations: {reservations.Count}\n");
            Console.ResetColor();

            Console.WriteLine("Press any key to return...");
            Console.ReadKey();
        }

        private static void HandleViewReservationById(ReservationServices service)
        {
            Console.Clear();
            Console.Write("Enter Reservation ID to search: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Invalid ID format!");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\n[Process] Fetching integrated reservation data from database...");

            // 🌟 استدعاء السيرفيس الجديدة المدمجة
            var res = service.GetReservationWithDetailsById(id);

            // لو الحجز مش موجود
            if (res == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n[Info] Reservation with ID ({id}) was not found.");
                Console.ResetColor();
                Console.WriteLine("\nPress any key to return...");
                Console.ReadKey();
                return;
            }

            // 🌟 قراءة البيانات مباشرة من الـ Navigation Properties اللي السيرفيس جابتها
            string customerName = res.Customer != null
                ? $"{res.Customer.FullName.First} {res.Customer.FullName.middel} {res.Customer.FullName.last}"
                : "Unknown Customer";

            string roomNum = res.Room != null ? res.Room.RoomNumber.ToString() : "N/A";

            string hotelName = (res.Room != null && res.Room.Hotel != null)
                ? res.Room.Hotel.Name
                : "N/A";

            // حساب عدد الليالي من الـ DateOnly بشكل آمن
            int nights = (res.CheckOut.ToDateTime(TimeOnly.MinValue) - res.CheckIn.ToDateTime(TimeOnly.MinValue)).Days;

            // عرض البيانات بشكل منسق وجذاب
            Console.WriteLine("\n====================================================");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($" 📜 Integrated Reservation Details (ID: {res.id})");
            Console.ResetColor();
            Console.WriteLine("====================================================");
            Console.WriteLine($"* Customer Name : {customerName}");
            Console.WriteLine($"* Hotel Branch  : {hotelName}"); // 🌟 اسم الأوتيل منور هنا
            Console.WriteLine($"* Room Number   : {roomNum} (ID: {res.RoomId})");
            Console.WriteLine($"* Check-In Date : {res.CheckIn:yyyy-MM-dd}");
            Console.WriteLine($"* Check-Out Date: {res.CheckOut:yyyy-MM-dd}");
            Console.WriteLine($"* Duration      : {nights} Nights");
            Console.WriteLine("----------------------------------------------------");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"* Total Price   : {res.TotalPrice:N0} EGP");
            Console.ResetColor();
            Console.WriteLine("====================================================");

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

        private static void HandleAddReservation(ReservationServices service, RoomServices roomService, CustomerServices customerService)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("--- Create New Booking ---");
            Console.ResetColor();

            Console.Write("Enter Customer ID: ");
            if (!int.TryParse(Console.ReadLine(), out int customerId) || customerService.GetCustomerById(customerId) == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Customer ID does not exist!");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.Write("Enter Target Room ID: ");
            if (!int.TryParse(Console.ReadLine(), out int roomId))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Invalid Room ID!");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            var room = roomService.GetRoomById(roomId);
            if (room == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Room ID does not exist!");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            if (!room.IsAvailable)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("[Warning] This room is already Booked! Choose another room.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            // get the date
            Console.Write("Enter Check-In Date (yyyy-mm-dd): ");
            if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly checkIn))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Invalid date format!");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.Write("Enter Check-Out Date (yyyy-mm-dd): ");
            if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly checkOut) || checkOut <= checkIn)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Check-out must be after check-in date!");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            // calcualte the price based on number of days
            int totalNights = (checkOut.ToDateTime(TimeOnly.MinValue) - checkIn.ToDateTime(TimeOnly.MinValue)).Days;
            decimal calculatedTotal = totalNights * room.Price;

            var newRes = new Reservation
            {
                CustomerId = customerId,
                RoomId = roomId,
                CheckIn = checkIn,   
                CheckOut = checkOut, 
                TotalPrice = calculatedTotal
            };

            service.AddReservation(newRes);

            room.IsAvailable = false;
            roomService.UpdateRoom(room);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[Success] Booking confirmed for {totalNights} nights. Total: {calculatedTotal:N0} EGP!");
            Console.ResetColor();
            Console.ReadKey();
        }

        private static void HandleUpdateReservation(ReservationServices service)
        {
            Console.Clear();
            Console.Write("Enter Reservation ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Invalid ID!");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            var res = service.GetReservationById(id);
            if (res == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n[Info] Reservation not found.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\n(Press Enter to keep current date values)");

            
            Console.Write($"New Check-In [{res.CheckIn:yyyy-MM-dd}]: ");
            string checkInInput = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(checkInInput) && DateOnly.TryParse(checkInInput, out DateOnly newCheckIn))
            {
                res.CheckIn = newCheckIn;
            }

            Console.Write($"New Check-Out [{res.CheckOut:yyyy-MM-dd}]: ");
            string checkOutInput = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(checkOutInput) && DateOnly.TryParse(checkOutInput, out DateOnly newCheckOut) && newCheckOut > res.CheckIn)
            {
                res.CheckOut = newCheckOut;
            }

            service.UpdateReservation(res);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n[Success] Reservation updated successfully.");
            Console.ResetColor();
            Console.ReadKey();
        }

        private static void HandleDeleteReservation(ReservationServices service, RoomServices roomService)
        {
            Console.Clear();
            Console.Write("Enter Reservation ID to cancel: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Invalid ID!");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            var res = service.GetReservationById(id);
            if (res == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n[Info] Reservation not found.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.Write($"Are you sure you want to cancel Reservation ID ({id})? (yes/no): ");
            string confirm = Console.ReadLine()?.Trim().ToLower();

            if (confirm == "yes" || confirm == "y")
            {
                var room = roomService.GetRoomById(res.RoomId);
                if (room != null)
                {
                    room.IsAvailable = true;
                    roomService.UpdateRoom(room);
                }

                service.DeleteReservation(id);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n[Success] Reservation cancelled and Room is now Available.");
                Console.ResetColor();
            }
            Console.ReadKey();
        }
    



    }
}
