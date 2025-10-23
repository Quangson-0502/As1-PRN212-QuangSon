using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using FUMiniHotelSystem.DataAccess.Models;

namespace FUMiniHotelSystem.DataAccess.Services
{
    public class JsonDataService
    {
        private static JsonDataService _instance;
        private static readonly object _lock = new object();
        
        public List<Customer> Customers { get; private set; }
        public List<Room> Rooms { get; private set; }
        public List<RoomType> RoomTypes { get; private set; }
        public List<Booking> Bookings { get; private set; }
        public List<InventoryItem> InventoryItems { get; private set; }
        public List<string> Categories { get; private set; }

        private JsonDataService()
        {
            LoadData();
        }

        public static JsonDataService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                            _instance = new JsonDataService();
                    }
                }
                return _instance;
            }
        }

        private void LoadData()
        {
            try
            {
                // Try multiple possible paths for Data.json
                string[] possiblePaths = {
                    "Data.json",
                    "StudentNameWPF/Data.json",
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data.json"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "StudentNameWPF", "Data.json"),
                    Path.Combine(Directory.GetCurrentDirectory(), "Data.json"),
                    Path.Combine(Directory.GetCurrentDirectory(), "StudentNameWPF", "Data.json"),
                    // Add more specific paths for the project structure
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "StudentNameWPF", "Data.json"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "StudentNameWPF", "Data.json"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "StudentNameWPF", "Data.json"),
                    // Try to find the solution root and look for Data.json
                    FindSolutionRoot() + "/StudentNameWPF/Data.json"
                };
                
                string jsonString = null;
                string usedPath = null;
                foreach (var path in possiblePaths)
                {
                    var fullPath = Path.GetFullPath(path);
                    System.Diagnostics.Debug.WriteLine($"Checking path: {fullPath}");
                    if (File.Exists(fullPath))
                    {
                        jsonString = File.ReadAllText(fullPath);
                        usedPath = fullPath;
                        System.Diagnostics.Debug.WriteLine($"Found Data.json at: {fullPath}");
                        break;
                    }
                }
                
                if (jsonString == null)
                {
                    // Create default data if file not found
                    System.Diagnostics.Debug.WriteLine("Data.json not found in any expected location, creating default data");
                    CreateDefaultData();
                    return;
                }
                
                var data = JsonSerializer.Deserialize<JsonData>(jsonString);
                
                Customers = data.Customers ?? new List<Customer>();
                Rooms = data.Rooms ?? new List<Room>();
                RoomTypes = data.RoomTypes ?? new List<RoomType>();
                Bookings = data.Bookings ?? new List<Booking>();
                InventoryItems = data.InventoryItems ?? new List<InventoryItem>();
                Categories = data.Categories ?? new List<string>();
                
                // Store the path we used for saving later
                _dataFilePath = usedPath;
                
                // Debug: Log loaded data
                System.Diagnostics.Debug.WriteLine($"Loaded {Customers.Count} customers from {usedPath}");
                foreach (var customer in Customers)
                {
                    System.Diagnostics.Debug.WriteLine($"Customer: {customer.EmailAddress} - {customer.CustomerFullName}");
                }
                
                // Check specifically for admin user
                var adminCustomer = Customers.FirstOrDefault(c => c.EmailAddress == "admin@FUMiniHotelSystem.com");
                if (adminCustomer != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Admin customer found: {adminCustomer.CustomerFullName} - Status: {adminCustomer.CustomerStatus}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Admin customer NOT found in loaded data");
                }
            }
            catch (Exception ex)
            {
                // Initialize empty lists if file doesn't exist or is invalid
                System.Diagnostics.Debug.WriteLine($"Error loading data: {ex.Message}");
                CreateDefaultData();
            }
        }
        
        private string _dataFilePath = "Data.json";
        
        private void CreateDefaultData()
        {
            Customers = new List<Customer>();
            Rooms = new List<Room>();
            RoomTypes = new List<RoomType>();
            Bookings = new List<Booking>();
            InventoryItems = new List<InventoryItem>();
            Categories = new List<string> { "Cleaning Supplies", "Kitchen Items", "Bathroom Amenities", "Bedding", "Electronics", "Maintenance" };
        }

        private string FindSolutionRoot()
        {
            // Start from the current directory and go up to find the solution root
            var currentDir = Directory.GetCurrentDirectory();
            var dir = new DirectoryInfo(currentDir);
            
            while (dir != null)
            {
                // Look for .sln files in the current directory
                var slnFiles = dir.GetFiles("*.sln");
                if (slnFiles.Length > 0)
                {
                    return dir.FullName;
                }
                dir = dir.Parent;
            }
            
            // Fallback to current directory if no solution found
            return currentDir;
        }

        public void SaveData()
        {
            try
            {
                var data = new JsonData
                {
                    Customers = Customers,
                    Rooms = Rooms,
                    RoomTypes = RoomTypes,
                    Bookings = Bookings,
                    InventoryItems = InventoryItems,
                    Categories = Categories
                };
                
                string jsonString = JsonSerializer.Serialize(data, new JsonSerializerOptions 
                { 
                    WriteIndented = true 
                });
                
                // Save to the same path we loaded from, or default path
                File.WriteAllText(_dataFilePath, jsonString);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error saving data: {ex.Message}");
            }
        }
    }

    public class JsonData
    {
        public List<Customer> Customers { get; set; }
        public List<Room> Rooms { get; set; }
        public List<RoomType> RoomTypes { get; set; }
        public List<Booking> Bookings { get; set; }
        public List<InventoryItem> InventoryItems { get; set; }
        public List<string> Categories { get; set; }
    }
}
