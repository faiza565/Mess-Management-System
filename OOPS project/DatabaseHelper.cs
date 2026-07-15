using System.Data.SQLite;
using System.IO;
using System.Collections.Generic;

namespace OOPS_project
{
    public static class DatabaseHelper
    {
        private static string dbFile = "MessManagement.db";
        private static string connectionString = $"Data Source={dbFile};Version=3;Journal Mode=Wal;Pooling=False;Default Timeout=30;";

        public static void InitializeDatabase()
        {
            if (!File.Exists(dbFile))
            {
                SQLiteConnection.CreateFile(dbFile);
            }
            CreateTables();
            SeedMenuItems();   // includes breakfast, lunch, dinner
            SeedExtraItems();
            SeedUsers();
        }

        private static void CreateTables()
        {
            using (var conn = GetConnection())
            {
                conn.Open();

                // Enable WAL mode
                using (var cmd = new SQLiteCommand("PRAGMA journal_mode=WAL;", conn))
                    cmd.ExecuteNonQuery();

                // MealAttendance table
                string mealSql = @"
                    CREATE TABLE IF NOT EXISTS MealAttendance (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserEmail TEXT,
                        Date TEXT,
                        Breakfast INTEGER DEFAULT 0,
                        Lunch INTEGER DEFAULT 0,
                        Dinner INTEGER DEFAULT 0,
                        UNIQUE(UserEmail, Date)
                    )";
                using (var cmd = new SQLiteCommand(mealSql, conn))
                    cmd.ExecuteNonQuery();

                // MenuItems table (for breakfast, lunch, dinner)
                string menuSql = @"
                    CREATE TABLE IF NOT EXISTS MenuItems (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        DayOfWeek INTEGER NOT NULL,
                        MealType TEXT NOT NULL,
                        DishName TEXT NOT NULL,
                        Description TEXT,
                        Price INTEGER,
                        ImagePath TEXT,
                        UNIQUE(DayOfWeek, MealType, DishName)
                    )";
                using (var cmd = new SQLiteCommand(menuSql, conn))
                    cmd.ExecuteNonQuery();

                // Cart table
                string cartSql = @"
                    CREATE TABLE IF NOT EXISTS Cart (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserEmail TEXT,
                        ItemName TEXT,
                        Quantity INTEGER,
                        Price INTEGER,
                        DateAdded TEXT
                    )";
                using (var cmd = new SQLiteCommand(cartSql, conn))
                    cmd.ExecuteNonQuery();

                // ExtraItems table (for fast food / extra services)
                string extraSql = @"
                    CREATE TABLE IF NOT EXISTS ExtraItems (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Price INTEGER NOT NULL,
                        ImagePath TEXT,
                        Category TEXT
                    )";
                using (var cmd = new SQLiteCommand(extraSql, conn))
                    cmd.ExecuteNonQuery();

                string ordersSql = @"
                      CREATE TABLE IF NOT EXISTS Orders (
                      Id INTEGER PRIMARY KEY AUTOINCREMENT,
                      UserEmail TEXT,
                      OrderDate TEXT,
                      TotalAmount INTEGER,
                      Status TEXT
                 )";
                using (var cmd = new SQLiteCommand(ordersSql, conn))
                    cmd.ExecuteNonQuery();

                string orderItemsSql = @"
                   CREATE TABLE IF NOT EXISTS OrderItems (
                   Id INTEGER PRIMARY KEY AUTOINCREMENT,
                   OrderId INTEGER,
                   ItemName TEXT,
                   Quantity INTEGER,
                   Price INTEGER,
                   FOREIGN KEY(OrderId) REFERENCES Orders(Id)
                  )";
                using (var cmd = new SQLiteCommand(orderItemsSql, conn))
                    cmd.ExecuteNonQuery();

                string usersSql = @"
                   CREATE TABLE IF NOT EXISTS Users (
                      Id INTEGER PRIMARY KEY AUTOINCREMENT,
                      Email TEXT UNIQUE,
                      Password TEXT,
                      FullName TEXT,
                      EmployeeNumber TEXT,
                      ContactNumber TEXT,
                      Role TEXT
                  )";
                using (var cmd = new SQLiteCommand(usersSql, conn))
                    cmd.ExecuteNonQuery();

                string notifSql = @"
                CREATE TABLE IF NOT EXISTS Notifications (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserEmail TEXT,
                    Message TEXT,
                    IsRead INTEGER DEFAULT 0,
                    CreatedAt TEXT
                )";
                using (var cmd = new SQLiteCommand(notifSql, conn))
                    cmd.ExecuteNonQuery();

                string complaintsSql = @"
                CREATE TABLE IF NOT EXISTS Complaints (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserEmail TEXT,
                    Title TEXT,
                    Message TEXT,
                    Status TEXT DEFAULT 'Pending',
                    Reply TEXT,
                    CreatedAt TEXT,
                    RepliedAt TEXT
                )";
                using (var cmd = new SQLiteCommand(complaintsSql, conn))
                    cmd.ExecuteNonQuery();
            }
        }

        private static void SeedMenuItems()
        {
            using (var conn = GetConnection())
            {
                conn.Open();

                // ================= BREAKFAST (every day) =================
                var breakfastItems = new[]
                {
                    ("half egg fry", 50, "breakfast_half_egg_fry.png"),
                    ("channa", 150, "breakfast_channa.png"),
                    ("paratha", 80, "breakfast_paratha.png"),
                    ("muffins", 250, "breakfast_muffins.png"),
                    ("pancake", 300, "breakfast_pancake.png"),
                   ("peanut butter chia jam banana toast", 350, "breakfast_peanut_toast.png")
                };
                foreach (var (name, price, img) in breakfastItems)
                {
                    string sql = @"INSERT OR IGNORE INTO MenuItems (DayOfWeek, MealType, DishName, Price, ImagePath) 
                                   VALUES (-1, 'Breakfast', @name, @price, @img)";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@img", $"Images/Breakfast/{img}");
                        cmd.ExecuteNonQuery();
                    }
                }

                // ================= LUNCH (weekday‑specific) =================
                var lunchMenu = new Dictionary<int, (string dish, int price, string img)[]>
                {
                    { 1, new[] { ("Veg Biryani", 80, "veg_biryani.png"), ("Butter Naan", 30, "butter_naan.png"), ("Dal Makhani", 60, "dal_makhani.png") } },
                    { 2, new[] { ("Chicken Curry", 120, "chicken_curry.png"), ("Jeera Rice", 50, "jeera_rice.png"), ("Raita", 20, "raita.png") } },
                    { 3, new[] { ("Fish Fry", 150, "fish_fry.png"), ("Steamed Rice", 40, "steamed_rice.png"), ("Lemon Pickle", 10, "lemon_pickle.png") } },
                    { 4, new[] { ("Paneer Butter Masala", 100, "paneer_masala.png"), ("Garlic Naan", 35, "garlic_naan.png"), ("Salad", 15, "salad.png") } },
                    { 5, new[] { ("Egg Curry", 90, "egg_curry.png"), ("Paratha", 25, "paratha.png"), ("Onion Chutney", 10, "onion_chutney.png") } },
                    { 6, new[] { ("Mutton Rogan Josh", 180, "mutton_rogan.png"), ("Kashmiri Rice", 60, "kashmiri_rice.png"), ("Kheer", 40, "kheer.png") } },
                    { 0, new[] { ("Aloo Paratha", 40, "aloo_paratha.png"), ("Curd", 15, "curd.png"), ("Mixed Pickle", 10, "mixed_pickle.png") } }
                };
                foreach (var kv in lunchMenu)
                {
                    int day = kv.Key;
                    foreach (var (dish, price, img) in kv.Value)
                    {
                        string sql = @"INSERT OR IGNORE INTO MenuItems (DayOfWeek, MealType, DishName, Price, ImagePath) 
                                       VALUES (@day, 'Lunch', @name, @price, @img)";
                        using (var cmd = new SQLiteCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@day", day);
                            cmd.Parameters.AddWithValue("@name", dish);
                            cmd.Parameters.AddWithValue("@price", price);
                            cmd.Parameters.AddWithValue("@img", $"Images/Lunch/{img}");
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                // ================= DINNER (weekday‑specific) =================
                var dinnerMenu = new Dictionary<int, (string dish, int price, string img)[]>
                {
                    { 0, new[] { ("Sunday Special Chicken Roast", 800, "dinner_sun_roast.png"),
                                 ("Garlic Butter Rice", 120, "dinner_sun_rice.png"),
                                 ("Coleslaw", 60, "dinner_sun_coleslaw.png") } },
                    { 1, new[] { ("Chicken Karahi", 600, "dinner_mon_karahi.png"),
                                 ("Roti", 20, "dinner_mon_roti.png"),
                                 ("Raita", 50, "dinner_mon_raita.png") } },
                    { 2, new[] { ("Mutton Korma", 750, "dinner_tue_korma.png"),
                                 ("Naan", 30, "dinner_tue_naan.png"),
                                 ("Salad", 30, "dinner_tue_salad.png") } },
                    { 3, new[] { ("Beef Biryani", 650, "dinner_wed_biryani.png"),
                                 ("Mirchi Ka Salan", 80, "dinner_wed_salan.png"),
                                 ("Raita", 50, "dinner_wed_raita.png") } },
                    { 4, new[] { ("Daal Chana", 250, "dinner_thu_daal.png"),
                                 ("Steamed Rice", 40, "dinner_thu_rice.png"),
                                 ("Pickle", 20, "dinner_thu_pickle.png") } },
                    { 5, new[] { ("Chicken Seekh Kabab", 400, "dinner_fri_kabab.png"),
                                 ("Paratha", 25, "dinner_fri_paratha.png"),
                                 ("Chutney", 20, "dinner_fri_chutney.png") } },
                    { 6, new[] { ("Palak Paneer", 450, "dinner_sat_paneer.png"),
                                 ("Garlic Naan", 35, "dinner_sat_naan.png"),
                                 ("Onion Rings", 100, "dinner_sat_onion.png") } }
                };
                foreach (var kv in dinnerMenu)
                {
                    int day = kv.Key;
                    foreach (var (dish, price, img) in kv.Value)
                    {
                        string sql = @"INSERT OR IGNORE INTO MenuItems (DayOfWeek, MealType, DishName, Price, ImagePath) 
                                       VALUES (@day, 'Dinner', @name, @price, @img)";
                        using (var cmd = new SQLiteCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@day", day);
                            cmd.Parameters.AddWithValue("@name", dish);
                            cmd.Parameters.AddWithValue("@price", price);
                            cmd.Parameters.AddWithValue("@img", $"Images/Dinner/{img}");
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        private static void SeedExtraItems()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var items = new[]
                {
                    ("Zinger Roll", 350, "Images/Extra/zinger_roll.png", "Fast Food"),
                    ("Chicken Broast (2 pcs)", 750, "Images/Extra/broast.png", "Fast Food"),
                    ("Chicken Sandwich", 450, "Images/Extra/sandwich.png", "Fast Food"),
                    ("Zinger Burger", 500, "Images/Extra/zinger_burger.png", "Fast Food"),
                    ("French Fries", 250, "Images/Extra/fries.png", "Fast Food"),
                    ("Soft Drink (500ml)", 100, "Images/Extra/soft_drink.png", "Drinks"),
                    ("Mineral Water (500ml)", 80, "Images/Extra/water.png", "Drinks"),
                    ("Fresh Juice (Mixed)", 250, "Images/Extra/juice.png", "Drinks")
                };
                foreach (var (name, price, img, category) in items)
                {
                    string sql = @"INSERT OR IGNORE INTO ExtraItems (Name, Price, ImagePath, Category) 
                                   VALUES (@name, @price, @img, @cat)";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@img", img);
                        cmd.Parameters.AddWithValue("@cat", category);
                        cmd.ExecuteNonQuery();
                    }
                }
            
            var dessertItems = new[]
           {
               ("Gulab Jamun (2pcs)", 120, "Images/Desserts/gulab_jamun.png", "Dessert"),
               ("Ras Malai", 150, "Images/Desserts/ras_malai.png", "Dessert"),
               ("Chocolate Brownie", 250, "Images/Desserts/brownie.png", "Dessert"),
               ("Vanilla Ice Cream Cup", 180, "Images/Desserts/ice_cream.png", "Dessert"),
               ("Fruit Trifle", 300, "Images/Desserts/trifle.png", "Dessert"),
               ("Jalebi (250g)", 100, "Images/Desserts/jalebi.png", "Dessert"),
               ("Kheer", 150, "Images/Desserts/kheer.png", "Dessert"),
               ("Carrot Cake Slice", 280, "Images/Desserts/carrot_cake.png", "Dessert")
                      };
            foreach (var (name, price, img, cat) in dessertItems)
            {
                string sql = @"INSERT OR IGNORE INTO ExtraItems (Name, Price, ImagePath, Category) 
                   VALUES (@name, @price, @img, @cat)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@img", img);
                    cmd.Parameters.AddWithValue("@cat", cat);
                    cmd.ExecuteNonQuery();
                }
            }
        }
      }

        private static void SeedUsers()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var users = new[]
                {
            ("admin@gmail.com", "admin123", "Admin User", "ADMIN001", "03001234567", "Admin"),
            ("user1@gmail.com", "user123", "Ahmed Ali", "EMP001", "03001234567", "User"),
            ("sara.khan@gmail.com", "sara123", "Sara Khan", "EMP002", "03004445555", "User"),
            ("chef@gmail.com", "chef123", "Chef Supervisor", "CHEF001", "03009998888", "ChefSupervisor")
        };
                foreach (var (email, pass, name, empNo, contact, role) in users)
                {
                    string sql = @"INSERT OR IGNORE INTO Users (Email, Password, FullName, EmployeeNumber, ContactNumber, Role) 
                           VALUES (@email, @pass, @name, @empNo, @contact, @role)";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@pass", pass);
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@empNo", empNo);
                        cmd.Parameters.AddWithValue("@contact", contact);
                        cmd.Parameters.AddWithValue("@role", role);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }
    }
}