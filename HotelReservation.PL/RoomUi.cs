using HotelReservation.BLL.Services;
using HotelReservation.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelReservation.PL
{

        public static class RoomUi
        {
            public static void Display(RoomServices roomService, HotelServices hotelService)
            {
                while (true)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("====================================================");
                    Console.WriteLine("||               ROOM MANAGEMENT                  ||");
                    Console.WriteLine("====================================================");
                    Console.ResetColor();

                    Console.WriteLine("1. View All Rooms");
                    Console.WriteLine("2. Find Room By ID");
                    Console.WriteLine("3. Add New Room To Hotel");
                    Console.WriteLine("4. Update Room Details");
                    Console.WriteLine("5. Delete Room");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("6. Back to Main Menu");
                    Console.ResetColor();
                    Console.WriteLine("====================================================");

                    Console.Write("Select an option (1-6): ");
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                    case "1":
                        HandleViewAllRooms(roomService,hotelService);
                        break;
                    case "2":
                        HandleViewRoomById(roomService,hotelService);
                        break;
                    case "3":
                        HandleAddRoom(roomService, hotelService);
                        break;
                    case "4":
                        HandleUpdateRoom(roomService);
                        break;
                    case "5":
                        HandleDeleteRoom(roomService);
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

            private static void HandleViewAllRooms(RoomServices service, HotelServices hotelService)
        {
            Console.Clear();
            Console.WriteLine("\n[Process] Fetching rooms data from database...");

            // get all rooms 
            var rooms = service.GetAllRooms();

            // if no rooms 
            if (rooms == null || rooms.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n[Info] No rooms registered in the system yet.");
                Console.ResetColor();
                Console.WriteLine("\nPress any key to return...");
                Console.ReadKey();
                return;
            }

            // draw the main table
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("┌───────┬─────────────┬───────────────┬───────────────┬──────────────┬──────────────────────────────┐");
            Console.WriteLine(string.Format("│ {0,-5} │ {1,-11} │ {2,-13} │ {3,-13} │ {4,-12} │ {5,-28} │", "ID", "Room Number", "Capacity", "Price / Night", "Status", "Hotel Branch"));
            Console.WriteLine("├───────┼─────────────┼───────────────┼───────────────┼──────────────┼──────────────────────────────┤");
            Console.ResetColor();

            foreach (var r in rooms)
            {
                var hotel = hotelService.GetHotelById(r.HotelId);
                string hotelName = hotel != null ? hotel.Name : "Unknown Hotel";

                Console.Write("│ ");
                Console.ForegroundColor = ConsoleColor.DarkYellow; // id
                Console.Write(string.Format("{0,-5}", r.id));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.White; // Room number
                Console.Write(string.Format("{0,-11}", r.RoomNumber));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.Magenta; // capacity
                Console.Write(string.Format("{0,-13}", r.Capacity));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.Green; // price
                Console.Write(string.Format("{0,-13}", $"{r.Price:N0} EGP"));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                // show the isAvailable value 
                if (r.IsAvailable)
                {
                    Console.ForegroundColor = ConsoleColor.Green; // green if available
                    Console.Write(string.Format("{0,-12}", "Available"));
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red; // red if unavailable
                    Console.Write(string.Format("{0,-12}", "Booked"));
                }
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.Cyan; // show the hotel name
                Console.Write(string.Format("{0,-28}", hotelName.Length > 28 ? hotelName.Substring(0, 25) + "..." : hotelName));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(" │");
            }

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("└───────┴─────────────┴───────────────┴───────────────┴──────────────┴──────────────────────────────┘");
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($"\n[Summary] Total Registered Rooms: {rooms.Count}\n");
            Console.ResetColor();

            Console.WriteLine("Press any key to return...");
            Console.ReadKey();
        }

            private static void HandleViewRoomById(RoomServices service, HotelServices hotelService)
        {
            Console.Clear();
            Console.Write("Enter Room ID to search: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Invalid ID format! Please enter a valid number.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\n[Process] Fetching room data from database...");

            // service back only room
            var r = service.GetRoomById(id);

            // if no room 
            if (r == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n[Info] Room with ID ({id}) was not found.");
                Console.ResetColor();
                Console.WriteLine("\nPress any key to return...");
                Console.ReadKey();
                return;
            }

            // get hotel details by id in room 
            var hotel = hotelService.GetHotelById(r.HotelId);
            string hotelName = hotel != null ? hotel.Name : "Unknown Hotel";

            // draw table for rooms 
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("┌───────┬─────────────┬───────────────┬───────────────┬──────────────┬──────────────────────────────┐");
            Console.WriteLine(string.Format("│ {0,-5} │ {1,-11} │ {2,-13} │ {3,-13} │ {4,-12} │ {5,-28} │", "ID", "Room Number", "Capacity", "Price / Night", "Status", "Hotel Branch"));
            Console.WriteLine("├───────┼─────────────┼───────────────┼───────────────┼──────────────┼──────────────────────────────┤");
            Console.ResetColor();

            Console.Write("│ ");
            Console.ForegroundColor = ConsoleColor.DarkYellow; // room id 
            Console.Write(string.Format("{0,-5}", r.id));
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write(" │ ");

            Console.ForegroundColor = ConsoleColor.White; // room number
            Console.Write(string.Format("{0,-11}", r.RoomNumber));
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write(" │ ");

            Console.ForegroundColor = ConsoleColor.Magenta; // capacity
            Console.Write(string.Format("{0,-13}", r.Capacity));
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write(" │ ");

            Console.ForegroundColor = ConsoleColor.Green; // price
            Console.Write(string.Format("{0,-13}", $"{r.Price:N0} EGP"));
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write(" │ ");

            if (r.IsAvailable)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(string.Format("{0,-12}", "Available"));
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write(string.Format("{0,-12}", "Booked"));
            }
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write(" │ ");

            Console.ForegroundColor = ConsoleColor.Cyan; // name of the hotel
            Console.Write(string.Format("{0,-28}", hotelName.Length > 28 ? hotelName.Substring(0, 25) + "..." : hotelName));
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(" │");

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("└───────┴─────────────┴───────────────┴───────────────┴──────────────┴──────────────────────────────┘");
            Console.ResetColor();

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

            private static void HandleAddRoom(RoomServices service, HotelServices hotelService)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("--- Add New Room To Hotel Branch ---");
            Console.ResetColor();

            Console.Write("Enter Target Hotel ID: ");
            if (!int.TryParse(Console.ReadLine(), out int hotelId))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Invalid Hotel ID format!");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            // get hotel details by id in room 
            var hotel = hotelService.GetHotelById(hotelId);

            // if no hotel
            if (hotel == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[Error] Cannot add room. Hotel ID ({hotelId}) does not exist in database!");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[Verified] Adding room to Hotel: {hotel.Name}");
            Console.ResetColor();

            Console.Write("\nEnter Room Number (e.g., 101, 204): ");
            if (!int.TryParse(Console.ReadLine(), out int roomNumber) || roomNumber <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Room Number must be a positive integer!");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.Write("Enter Room Capacity (Number of persons, e.g., 1, 2, 3): ");
            if (!int.TryParse(Console.ReadLine(), out int capacity) || capacity <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Capacity must be a valid positive number!");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.Write("Enter Price Per Night (EGP): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Price must be a valid positive number!");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            // Create room entity and map it
            var newRoom = new Room
            {
                RoomNumber = roomNumber,
                Capacity = capacity,
                Price = price,
                HotelId = hotelId,      // Matching your exact property 'HotelId'
                IsAvailable = true      // room is available by default
            };

            // service back only room
            service.AddRoom(newRoom);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n[Success] Room has been added to the hotel successfully!");
            Console.ResetColor();
            Console.ReadKey();
        }

            private static void HandleUpdateRoom(RoomServices service)
        {
            Console.Clear();
            Console.Write("Enter Room ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Invalid ID format! Please enter a valid number.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\n[Process] Fetching room data from database...");

            // service back only room
            var r = service.GetRoomById(id);

            // if no room 
            if (r == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n[Info] Room with ID ({id}) was not found.");
                Console.ResetColor();
                Console.WriteLine("\nPress any key to return...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\n--- Updating Data For Room ID: {r.id} ---");
            Console.WriteLine("(Press 'Enter' without typing to keep the current value)");

            // 1. Update Room Number
            Console.Write($"New Room Number [{r.RoomNumber}]: ");
            string numInput = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(numInput) && int.TryParse(numInput, out int newNum) && newNum > 0)
            {
                r.RoomNumber = newNum;
            }

            // 2. Update Capacity
            Console.Write($"New Capacity [{r.Capacity}]: ");
            string capInput = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(capInput) && int.TryParse(capInput, out int newCap) && newCap > 0)
            {
                r.Capacity = newCap;
            }

            // 3. Update Price
            Console.Write($"New Price Per Night [{r.Price:N0} EGP]: ");
            string priceInput = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(priceInput) && decimal.TryParse(priceInput, out decimal newPrice) && newPrice > 0)
            {
                r.Price = newPrice;
            }

            // 4. Update Status (Available / Booked)
            Console.Write($"Is Room Available? (Current: {(r.IsAvailable ? "yes" : "no")}) [yes/no]: ");
            string statusInput = Console.ReadLine()?.Trim().ToLower();
            if (!string.IsNullOrEmpty(statusInput))
            {
                if (statusInput == "yes" || statusInput == "y")
                {
                    r.IsAvailable = true;
                }
                else if (statusInput == "no" || statusInput == "n")
                {
                    r.IsAvailable = false;
                }
            }

            Console.WriteLine("\nUpdating room record in database...");

            // service back only room
            service.UpdateRoom(r);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[Success] Room ID ({r.id}) updated successfully!");
            Console.ResetColor();
            Console.ReadKey();
        }

            private static void HandleDeleteRoom(RoomServices service)
        {
            Console.Clear();
            Console.Write("Enter Room ID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Invalid ID format! Please enter a valid number.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\n[Process] Fetching room data from database...");

            // service back only room
            var r = service.GetRoomById(id);

            // if no room 
            if (r == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n[Info] Room with ID ({id}) was not found.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[Warning] You are about to delete Room Number: {r.RoomNumber}");
            Console.WriteLine("Warning: Deleting this room will remove it completely from the system!");
            Console.ResetColor();

            Console.Write("Are you sure you want to delete this room? (yes/no): ");
            string confirm = Console.ReadLine()?.Trim().ToLower();

            if (confirm == "yes" || confirm == "y")
            {
                Console.WriteLine("\nDeleting room record from database...");

                // service back only room
                service.DeleteRoom(id);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n[Success] Room has been deleted successfully.");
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
