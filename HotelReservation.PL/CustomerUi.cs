using HotelReservation.BLL.Services;
using HotelReservation.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace HotelReservation.PL
{
    public static class CustomerUi
    {
        public static void Display(CustomerServices customerService)
        {
            bool isRunning = true;
            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("    --- CUSTOMER MANAGEMENT ---    ");
                Console.WriteLine("========================================");
                Console.WriteLine("1 - View All Customers");
                Console.WriteLine("2 - View Customer By ID"); 
                Console.WriteLine("3 - Add New Customer");
                Console.WriteLine("4 - Update Customer Details"); 
                Console.WriteLine("5 - Delete Customer"); 
                Console.WriteLine("6 - Back to Main Menu"); 
                Console.WriteLine("========================================");
                Console.Write("Select an option (1-7): ");

                if (!int.TryParse(Console.ReadLine(), out int choice)) continue;

                Console.WriteLine("\n----------------------------------------");

                try
                {
                    switch (choice)
                    {
                        case 1:
                            HandleViewAllCustomers(customerService);
                            break;

                        case 2: 
                            HandleViewCustomerById(customerService);
                            break;

                        case 3:
                            HandleAddNewCustomer(customerService);
                            break;

                        case 4: // 🆕
                            HandleUpdateCustomer(customerService);
                            break;

                        case 5: // 🆕
                            HandleDeleteCustomer(customerService);
                            break;

                        case 6: 
                            isRunning = false;
                            continue;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[Error] {ex.Message}");
                    Console.ResetColor();
                }

                // Repeat the cycle
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }

        private static void HandleViewAllCustomers(CustomerServices service)
        {
            Console.WriteLine("\n[Process] Fetching customers data from database...");

            // Fetching all customers from BLL service (with Include inside it)
            var customers = service.GetAllCustomers();

            // Check if the database has any records
            if (customers == null || customers.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n[Info] No customers found in the system yet.");
                Console.ResetColor();
                return;
            }

            // 🌟 ترويق شكل الهيدر وتوسيع الخانات (الأسماء 30 خانة والإيميل 35 خانة والتليفونات 35 خانة)
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("┌───────┬──────────────────────────────┬───────────────────────────────────┬───────────────────────────────────┐");
            Console.WriteLine(string.Format("│ {0,-5} │ {1,-28} │ {2,-33} │ {3,-33} │", "ID", "Full Name", "Email Address", "Phone Numbers"));
            Console.WriteLine("├───────┼──────────────────────────────┼───────────────────────────────────┼───────────────────────────────────┤");
            Console.ResetColor();

            foreach (var c in customers)
            {
                // Concatenating full name securely
                string fullName = c.FullName != null
                    ? $"{c.FullName.First} {c.FullName.middel} {c.FullName.last}"
                    : "No Name Specified";

                // 📱 تجميع أرقام التليفونات كلها في سطر واحد رايق يفصل بينهم علامة الكومة أو الخط
                string allPhones = "No Phones";
                if (c.PhoneNumbers != null && c.PhoneNumbers.Count > 0)
                {
                    allPhones = string.Join(" , ", c.PhoneNumbers.Select(p => p.phoneNumber));
                }

                // طباعة صف البيانات بألوان متناسقة وخانات ثابتة العرض لضمان عدم تشوه الجدول
                Console.Write("│ ");
                Console.ForegroundColor = ConsoleColor.DarkYellow; // لون الـ ID
                Console.Write(string.Format("{0,-5}", c.id));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.White; // لون الاسم
                Console.Write(string.Format("{0,-28}", fullName.Length > 28 ? fullName.Substring(0, 25) + "..." : fullName));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.Cyan; // لون الإيميل
                Console.Write(string.Format("{0,-33}", c.email.Length > 33 ? c.email.Substring(0, 30) + "..." : c.email));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write(" │ ");

                Console.ForegroundColor = ConsoleColor.Green; // لون التليفونات
                Console.Write(string.Format("{0,-33}", allPhones.Length > 33 ? allPhones.Substring(0, 30) + "..." : allPhones));
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(" │");
            }

            // قفلة الجدول التمام
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("└───────┴──────────────────────────────┴───────────────────────────────────┴───────────────────────────────────┘");

            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($"\n[Summary] Total Registered Customers: {customers.Count}\n");
            Console.ResetColor();
        }

        private static void HandleViewCustomerById(CustomerServices service)
        {
            Console.Write("Enter Customer ID to search: ");

            // Validating that the input is a proper integer ID
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Invalid ID format! Please enter a valid number.");
                Console.ResetColor();
                return;
            }

            Console.WriteLine("\nSearching for customer in database...");

            // Fetching the customer from the BLL service
            var customer = service.GetCustomerById(id);

            // Handling null if the customer record doesn't exist
            if (customer == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n[Info] Customer with ID ({id}) was not found.");
                Console.ResetColor();
                return;
            }

            // Displaying customer basic info in a clean layout
            Console.WriteLine("\n========================================");
            Console.WriteLine("        --- CUSTOMER DETAILS ---        ");
            Console.WriteLine("========================================");
            Console.WriteLine($"Customer ID : {customer.id}");

            // Concatenating the composite owned entity attributes properly
            string fullName = customer.FullName != null
                ? $"{customer.FullName.First} {customer.FullName.middel} {customer.FullName.last}"
                : "No Name Specified";

            Console.WriteLine($"Full Name   : {fullName}"); // Fixed: printing the concatenated string variable
            Console.WriteLine($"Email Addr  : {customer.email}");

            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Registered Phone Numbers:");

            // 📱 Loop through multiple phone numbers using your exact properties
            if (customer.PhoneNumbers != null && customer.PhoneNumbers.Count > 0)
            {
                int counter = 1;
                foreach (var phoneObj in customer.PhoneNumbers)
                {
                    // Printing each phone number registered under 'phoneNumber'
                    Console.WriteLine($"  Phone {counter}: {phoneObj.phoneNumber}");
                    counter++;
                }
            }
            else
            {
                // If the collection is empty or null
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("  No phone numbers registered for this customer.");
                Console.ResetColor();
            }

            Console.WriteLine("========================================");
        }

        private static void HandleAddNewCustomer(CustomerServices service)
        {
            Console.WriteLine("\n--- Create New Customer Profile ---");

            Customer newCustomer = new Customer();
            newCustomer.FullName = new Name();
            newCustomer.PhoneNumbers = new List<CustomerPhoneNumbers>();

            Console.Write("Enter First Name: ");
            string firstName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(firstName))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] First name cannot be empty!");
                Console.ResetColor();
                return;
            }

            Console.Write("Enter Middle Name: ");
            string middleName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(middleName))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Middle name cannot be empty!");
                Console.ResetColor();
                return;
            }

            Console.Write("Enter Last Name: ");
            string lastName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(lastName))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Last name cannot be empty!");
                Console.ResetColor();
                return;
            }

            Console.Write("Enter Email Address: ");
            string email = Console.ReadLine();

            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (string.IsNullOrWhiteSpace(email) || !Regex.IsMatch(email, emailPattern))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Invalid email format! (Example: name@example.com)");
                Console.ResetColor();
                return;
            }

            newCustomer.FullName.First = firstName;
            newCustomer.FullName.middel = middleName;
            newCustomer.FullName.last = lastName;
            newCustomer.email = email;

            Console.WriteLine("\n--- Adding Phone Numbers ---");
            bool addMorePhones = true;
            string egyptPhonePattern = @"^01[0125][0-9]{8}$";

            while (addMorePhones)
            {
                Console.Write("Enter Egyptian Phone Number: ");
                string phoneNumber = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(phoneNumber) || !Regex.IsMatch(phoneNumber, egyptPhonePattern))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("[Error] Invalid Egyptian number! Must be 11 digits and start with 010, 011, 012, or 015.");
                    Console.ResetColor();
                    Console.Write("Do you want to try entering this phone number again? (yes/no): ");
                    string retry = Console.ReadLine()?.Trim().ToLower();
                    if (retry == "yes" || retry == "y") continue;
                    else break;
                }

                CustomerPhoneNumbers phoneObj = new CustomerPhoneNumbers();
                phoneObj.phoneNumber = phoneNumber;

                // 🌟 الـتـرقـيـع هـنـا: نربط الرقم بكائن العميل في الميموري فوراً
                phoneObj.Customer = newCustomer;

                newCustomer.PhoneNumbers.Add(phoneObj);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("[Success] Phone number temporary added.");
                Console.ResetColor();

                Console.Write("Do you want to add another phone number? (yes/no): ");
                string choice = Console.ReadLine()?.Trim().ToLower();
                if (choice != "yes" && choice != "y")
                {
                    addMorePhones = false;
                }
            }

            Console.WriteLine("\nSaving customer and phone numbers to database...");
            service.AddCustomer(newCustomer);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[Success] Customer registered successfully with System ID: {newCustomer.id}");
            Console.ResetColor();
        }

        private static void HandleUpdateCustomer(CustomerServices service)
        {
            Console.Clear();
            Console.Write("Enter Customer ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Invalid ID format! Please enter a valid number.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            // 1. Searching for the customer (Make sure Include(c => c.PhoneNumbers) is used inside this service method)
            var customer = service.GetCustomerById(id);
            if (customer == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n[Info] Customer with ID ({id}) was not found.");
                Console.ResetColor();
                Console.ReadKey();
                return;
            }

            // Safety checks for owned entities and collections
            if (customer.FullName == null)
            {
                customer.FullName = new Name();
            }

            if (customer.PhoneNumbers == null)
            {
                customer.PhoneNumbers = new List<CustomerPhoneNumbers>();
            }

            Console.WriteLine($"\n--- Updating Data For Customer ID: {customer.id} ---");
            Console.WriteLine("(Press 'Enter' without typing to keep the current value)");

            // Receiving names safely
            Console.Write($"Enter New First Name (Current: {customer.FullName.First}): ");
            string firstName = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(firstName))
            {
                customer.FullName.First = firstName;
            }

            Console.Write($"Enter New Middle Name (Current: {customer.FullName.middel}): ");
            string middleName = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(middleName))
            {
                customer.FullName.middel = middleName;
            }

            Console.Write($"Enter New Last Name (Current: {customer.FullName.last}): ");
            string lastName = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(lastName))
            {
                customer.FullName.last = lastName;
            }

            // Matching the email pattern
            Console.Write($"Enter New Email Address (Current: {customer.email}): ");
            string email = Console.ReadLine()?.Trim();

            if (!string.IsNullOrEmpty(email))
            {
                string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                if (!Regex.IsMatch(email, emailPattern))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("[Error] Invalid email format! Update cancelled. (Example: name@example.com)");
                    Console.ResetColor();
                    Console.ReadKey();
                    return;
                }
                customer.email = email;
            }

            // 📱 Multiple Egyptian phone numbers loop during update
            Console.Write("\nDo you want to add new phone numbers to this customer? (yes/no): ");
            string updatePhoneChoice = Console.ReadLine()?.Trim().ToLower();

            if (updatePhoneChoice == "yes" || updatePhoneChoice == "y")
            {
                bool addMorePhones = true;
                string egyptPhonePattern = @"^01[0125][0-9]{8}$";

                while (addMorePhones)
                {
                    Console.Write("Enter New Egyptian Phone Number: ");
                    string phoneNumber = Console.ReadLine()?.Trim();

                    // Validation 1: Regex Pattern Match
                    if (string.IsNullOrWhiteSpace(phoneNumber) || !Regex.IsMatch(phoneNumber, egyptPhonePattern))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("[Error] Invalid Egyptian number! Must be 11 digits and start with 010, 011, 012, or 015.");
                        Console.ResetColor();
                        Console.Write("Do you want to try entering this phone number again? (yes/no): ");
                        string retry = Console.ReadLine()?.Trim().ToLower();
                        if (retry == "yes" || retry == "y") continue;
                        else break;
                    }

                    // 🌟 Validation 2 (الترقيع الحرج): التشيك الذكي لمنع تكرار المفتاح وتجنب الـ Tracking Exception
                    if (customer.PhoneNumbers.Any(p => p.phoneNumber == phoneNumber))
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"[Warning] This phone number ({phoneNumber}) is already registered under this customer!");
                        Console.ResetColor();

                        Console.Write("Do you want to add a different phone number? (yes/no): ");
                        string retryDifferent = Console.ReadLine()?.Trim().ToLower();
                        if (retryDifferent == "yes" || retryDifferent == "y") continue;
                        else break;
                    }

                    // Create phone entity and map it securely
                    CustomerPhoneNumbers phoneObj = new CustomerPhoneNumbers();
                    phoneObj.phoneNumber = phoneNumber;
                    phoneObj.CustomerID = customer.id; // ربط الـ Foreign Key يدوياً
                    phoneObj.Customer = customer;      // ربط الـ Navigation Property

                    customer.PhoneNumbers.Add(phoneObj);

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("[Success] New phone number appended.");
                    Console.ResetColor();

                    Console.Write("Do you want to add another phone number? (yes/no): ");
                    string choice = Console.ReadLine()?.Trim().ToLower();
                    if (choice != "yes" && choice != "y")
                    {
                        addMorePhones = false;
                    }
                }
            }

            Console.WriteLine("\nUpdating customer record in database...");

            // Calling BLL to save changes safely inside the DB Context
            service.UpdateCustomer(customer);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[Success] Customer ID ({customer.id}) updated successfully!");
            Console.ResetColor();
            Console.ReadKey();
        }
        private static void HandleDeleteCustomer(CustomerServices service)
        {
            Console.Write("Enter Customer ID to delete: ");

            // 1. Validate that the input ID is a proper integer
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[Error] Invalid ID format! Please enter a valid number.");
                Console.ResetColor();
                return;
            }

            // 2. Fetch the customer first to double-check their existence and display their name before deletion
            var customer = service.GetCustomerById(id);
            if (customer == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n[Info] Customer with ID ({id}) was not found.");
                Console.ResetColor();
                return;
            }

            // 3. Displaying a confirmation message to ensure the user actually wants to perform this destructive action
            string fullName = customer.FullName != null
                ? $"{customer.FullName.First} {customer.FullName.middel} {customer.FullName.last}"
                : "No Name";

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[Warning] You are about to permanently delete Customer: {fullName} (ID: {customer.id})");
            Console.WriteLine("This action will automatically wipe out all their related Reservations and free up their booked rooms!");
            Console.ResetColor();

            Console.Write("Are you absolutely sure you want to delete this customer? (yes/no): ");
            string confirmation = Console.ReadLine()?.Trim().ToLower();

            if (confirmation == "yes" || confirmation == "y")
            {
                Console.WriteLine("\nProcessing deletion and updating room statuses...");

                // 4. Calling the BLL service to execute the cascade delete and room release logic
                service.DeleteCustomer(id);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n[Success] Customer ID ({id}) and all associated records have been deleted successfully.");
                Console.ResetColor();
            }
            else
            {
                // If the user cancelled the operation
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n[Cancelled] Deletion process aborted safely.");
                Console.ResetColor();
            }
        }


    }
}