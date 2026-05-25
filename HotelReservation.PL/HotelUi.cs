using HotelReservation.BLL.Services;
using HotelReservation.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelReservation.BLL;
using HotelReservation.DAL;

namespace HotelReservation.PL
{
    public static class HotelUi
    {
        public static void Display(HotelServices hotelService)
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("====================================================");
                Console.WriteLine("||               HOTEL MANAGEMENT                  ||");
                Console.WriteLine("====================================================");
                Console.ResetColor();

                Console.WriteLine("1. View All Hotels");
                Console.WriteLine("2. Find Hotel By ID");
                Console.WriteLine("3. Add New Hotel");
                Console.WriteLine("4. Update Hotel Details");
                Console.WriteLine("5. Delete Hotel");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("6. Back to Main Menu");
                Console.ResetColor();
                Console.WriteLine("====================================================");

                Console.Write("Select an option (1-6): ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        HandleViewAllHotels(hotelService);
                        break;
                    case "2":
                        HandleViewHotelById(hotelService);
                        break;
                    case "3":
                        HandleAddHotel(hotelService);
                        break;
                    case "4":
                        HandleUpdateHotel(hotelService);
                        break;
                    case "5":
                        HandleDeleteHotel(hotelService);
                        break;
                    case "6":
                        return; 
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\n[Error] Invalid choice! Press any key to try again...");
                        Console.ResetColor();
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void HandleViewAllHotels(HotelServices service)
        {
            Console.Clear();
            Console.WriteLine("\n[Process] Fetching hotels data...");

            var hotels = service.GetAllHotels();

            if (hotels == null || hotels.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n[Info] No hotels registered in the system yet.");
                Console.ResetColor();
                Console.WriteLine("\nPress any key to return...");
                Console.ReadKey();
                return;
            }

            // رسم الجدول الاحترافي بالـ Unicode
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("┌───────┬──────────────────────────────┬────────┬──────────────────────────────────────────────────────────────┐");
            Console.WriteLine(string.Format("│ {0,-5} │ {1,-28} │ {2,-6} │ {3,-60} │", "ID", "Hotel Name", "Rating", "Full Address (Country - City - Street)"));
            Console.WriteLine("├───────┼──────────────────────────────┼────────┼──────────────────────────────────────────────────────────────┤");
            Console.ResetColor();

            foreach (var h in hotels)
            {
                string address = h.Location != null
                    ? $"{h.Location.Countery}, {h.Location.City}, {h.Location.Street}"
                    : "No Address Specified";

                Console.Write("│ ");
                Console.ForegroundColor = ConsoleColor.DarkYellow; // الـ ID
                Console.Write(string.Format("{0,-5}", h.id));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.White; // الاسم
                Console.Write(string.Format("{0,-28}", h.Name.Length > 28 ? h.Name.Substring(0, 25) + "..." : h.Name));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.Yellow; // الـ Stars
                Console.Write(string.Format("{0,-6}", $"{h.Rating} ★"));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.Cyan; // العنوان
                Console.Write(string.Format("{0,-60}", address.Length > 60 ? address.Substring(0, 57) + "..." : address));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(" │");
            }

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("└───────┴──────────────────────────────┴────────┴──────────────────────────────────────────────────────────────┘");
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($"\n[Summary] Total Available Hotels: {hotels.Count}\n");
            Console.ResetColor();

            Console.WriteLine("Press any key to return...");
            Console.ReadKey();
        }

        private static void HandleViewHotelById(HotelServices service)
        {
            Console.Clear();
            Console.Write("Enter Hotel ID to search: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Invalid ID format!");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            var hotel = service.GetHotelById(id);
            if (hotel == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n[Info] Hotel with ID ({id}) was not found.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\n====================================================");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($" Hotel Found Successfully (ID: {hotel.id})");
            Console.ResetColor();
            Console.WriteLine("====================================================");
            Console.WriteLine($"* Name   : {hotel.Name}");
            Console.WriteLine($"* Rating : {hotel.Rating} Stars (★)");
            if (hotel.Location != null)
            {
                Console.WriteLine($"* Country: {hotel.Location.Countery}");
                Console.WriteLine($"* City   : {hotel.Location.City}");
                Console.WriteLine($"* Street : {hotel.Location.Street}");
            }
            Console.WriteLine("====================================================");

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

        private static void HandleAddHotel(HotelServices service)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("--- Register New Hotel ---");
            Console.ResetColor();

            Console.Write("Enter Hotel Name: ");
            string name = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Hotel Name cannot be empty!");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.Write("Enter Rating (1 to 5 Stars): ");
            if (!int.TryParse(Console.ReadLine(), out int rating) || rating < 1 || rating > 5)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Rating must be a number between 1 and 5!");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            // قراءة الـ Owned Entity (Location)
            Console.WriteLine("\n--- Enter Hotel Address Details ---");
            Console.Write("Country: ");
            string country = Console.ReadLine()?.Trim();
            Console.Write("City: ");
            string city = Console.ReadLine()?.Trim();
            Console.Write("Street: ");
            string street = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(country) || string.IsNullOrEmpty(city) || string.IsNullOrEmpty(street))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] All address fields (Country, City, Street) are required!");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            // تجهيز الأوبجكت
            var newHotel = new Hotel
            {
                Name = name,
                Rating = rating,
                Location = new Location
                {
                    Countery = country,
                    City = city,
                    Street = street
                }
            };

            service.AddHotel(newHotel);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n[Success] Hotel has been registered successfully!");
            Console.ResetColor();
            Console.ReadKey();
        }

        private static void HandleUpdateHotel(HotelServices service)
        {
            Console.Clear();
            Console.Write("Enter Hotel ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Invalid ID format!");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            var hotel = service.GetHotelById(id);
            if (hotel == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n[Info] Hotel with ID ({id}) was not found.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nUpdating Hotel: {hotel.Name} (Leave blank to keep current value)");

            Console.Write($"New Name [{hotel.Name}]: ");
            string newName = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(newName)) hotel.Name = newName;

            Console.Write($"New Rating [{hotel.Rating} Stars]: ");
            string ratingInput = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(ratingInput))
            {
                if (int.TryParse(ratingInput, out int newRating) && newRating >= 1 && newRating <= 5)
                {
                    hotel.Rating = newRating;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("[Warning] Invalid rating entered! Keeping old value.");
                    Console.ResetColor();
                }
            }

            if (hotel.Location != null)
            {
                Console.Write($"New Country [{hotel.Location.Countery}]: ");
                string newCountry = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(newCountry)) hotel.Location.Countery = newCountry;

                Console.Write($"New City [{hotel.Location.City}]: ");
                string newCity = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(newCity)) hotel.Location.City = newCity;

                Console.Write($"New Street [{hotel.Location.Street}]: ");
                string newStreet = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(newStreet)) hotel.Location.Street = newStreet;
            }

            service.UpdateHotel(hotel);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n[Success] Hotel details updated successfully!");
            Console.ResetColor();
            Console.ReadKey();
        }

        private static void HandleDeleteHotel(HotelServices service)
        {
            Console.Clear();
            Console.Write("Enter Hotel ID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Invalid ID format!");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            var hotel = service.GetHotelById(id);
            if (hotel == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n[Info] Hotel with ID ({id}) was not found.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[Warning] You are about to permanently delete Hotel: {hotel.Name}");
            Console.WriteLine("Deleting this hotel might trigger cascade deletion for its related rooms and reservations!");
            Console.ResetColor();
            Console.Write("Are you sure? (yes/no): ");
            string confirm = Console.ReadLine()?.Trim().ToLower();

            if (confirm == "yes" || confirm == "y")
            {
                service.DeleteHotel(id);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n[Success] Hotel has been deleted successfully.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n[Cancelled] Deletion process aborted safely.");
                Console.ResetColor();
            }

            Console.ReadKey();
        }
    }
}
