// TestDataStore.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace Barbar.Tests
{
    // ==================== МОДЕЛИ ====================

    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Role { get; set; }
        public string Password { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string MasterType { get; set; }
        public double Rating { get; set; }
    }

    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public int Price { get; set; }
        public int Duration { get; set; }
    }

    public class Appointment
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Time { get; set; }
        public int UserId { get; set; }
        public int MasterId { get; set; }
        public int ServiceId { get; set; }
        public int OriginalPrice { get; set; }
        public int FinalPrice { get; set; }
        public int DiscountApplied { get; set; }
        public bool IsPaid { get; set; }
        public string PromocodeUsed { get; set; }
        public bool IsValid { get; set; }
    }

    public class Promocode
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public int DiscountPercent { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int? ServiceId { get; set; }
        public string Specialty { get; set; }
        public bool IsActive => ExpiryDate >= DateTime.Today;
    }

    public class MasterServiceLink
    {
        public int MasterId { get; set; }
        public int ServiceId { get; set; }
    }

    // ==================== ХРАНИЛИЩЕ ====================

    public static class TestDb
    {
        public static List<User> Users = new List<User>();
        public static List<Service> Services = new List<Service>();
        public static List<Appointment> Appointments = new List<Appointment>();
        public static List<Promocode> Promocodes = new List<Promocode>();
        public static List<MasterServiceLink> MasterServices = new List<MasterServiceLink>();

        private static int _nextUserId = 1;
        private static int _nextServiceId = 1;
        private static int _nextAppointmentId = 1;
        private static int _nextPromocodeId = 1;

        // Инициализация тестовыми данными
        public static void Initialize()
        {
            ClearAll();

            // Пользователи
            Users.Add(new User { Id = _nextUserId++, Name = "Админ", Email = "admin@test.com", Phone = "79990000001", Role = "admin", Password = "admin123", RegistrationDate = DateTime.Now.AddDays(-30) });
            Users.Add(new User { Id = _nextUserId++, Name = "Мастер Иван", Email = "ivan@test.com", Phone = "79990000002", Role = "master", Password = "master123", RegistrationDate = DateTime.Now.AddDays(-30), MasterType = "Барбер", Rating = 4.8 });
            Users.Add(new User { Id = _nextUserId++, Name = "Мастер Петр", Email = "petr@test.com", Phone = "79990000003", Role = "master", Password = "master123", RegistrationDate = DateTime.Now.AddDays(-30), MasterType = "Визажист", Rating = 4.9 });
            Users.Add(new User { Id = _nextUserId++, Name = "Клиент Анна", Email = "anna@test.com", Phone = "79990000004", Role = "client", Password = "client123", RegistrationDate = DateTime.Now.AddDays(-30) });
            Users.Add(new User { Id = _nextUserId++, Name = "Клиент Олег", Email = "oleg@test.com", Phone = "79990000005", Role = "client", Password = "client123", RegistrationDate = DateTime.Now.AddDays(-30) });

            // Услуги
            Services.Add(new Service { Id = _nextServiceId++, Name = "Мужская стрижка", Category = "Барбер", Price = 1500, Duration = 60 });
            Services.Add(new Service { Id = _nextServiceId++, Name = "Борода", Category = "Барбер", Price = 1000, Duration = 40 });
            Services.Add(new Service { Id = _nextServiceId++, Name = "Макияж", Category = "Визаж", Price = 3000, Duration = 90 });
            Services.Add(new Service { Id = _nextServiceId++, Name = "Ресницы", Category = "Визаж", Price = 2000, Duration = 60 });
            Services.Add(new Service { Id = _nextServiceId++, Name = "Массаж спины", Category = "Массаж", Price = 2500, Duration = 60 });

            // Связи мастер-услуга
            MasterServices.Add(new MasterServiceLink { MasterId = 2, ServiceId = 1 });
            MasterServices.Add(new MasterServiceLink { MasterId = 2, ServiceId = 2 });
            MasterServices.Add(new MasterServiceLink { MasterId = 3, ServiceId = 3 });
            MasterServices.Add(new MasterServiceLink { MasterId = 3, ServiceId = 4 });

            // Промокоды
            Promocodes.Add(new Promocode { Id = _nextPromocodeId++, Code = "DISCOUNT10", DiscountPercent = 10, ExpiryDate = DateTime.Now.AddMonths(1), ServiceId = 1 });
            Promocodes.Add(new Promocode { Id = _nextPromocodeId++, Code = "BARBER20", DiscountPercent = 20, ExpiryDate = DateTime.Now.AddMonths(1), Specialty = "Барбер" });
            Promocodes.Add(new Promocode { Id = _nextPromocodeId++, Code = "EXPIRED", DiscountPercent = 15, ExpiryDate = DateTime.Now.AddDays(-1) });
            Promocodes.Add(new Promocode { Id = _nextPromocodeId++, Code = "NEWYEAR", DiscountPercent = 25, ExpiryDate = DateTime.Now.AddMonths(2) });

            // Записи
            Appointments.Add(new Appointment { Id = _nextAppointmentId++, Date = DateTime.Today.AddDays(1), Time = "10:00", UserId = 4, MasterId = 2, ServiceId = 1, OriginalPrice = 1500, FinalPrice = 1500, DiscountApplied = 0, IsPaid = false, IsValid = true });
            Appointments.Add(new Appointment { Id = _nextAppointmentId++, Date = DateTime.Today.AddDays(1), Time = "12:00", UserId = 5, MasterId = 2, ServiceId = 2, OriginalPrice = 1000, FinalPrice = 900, DiscountApplied = 100, IsPaid = true, PromocodeUsed = "DISCOUNT10", IsValid = true });
            Appointments.Add(new Appointment { Id = _nextAppointmentId++, Date = DateTime.Today.AddDays(2), Time = "14:00", UserId = 4, MasterId = 3, ServiceId = 3, OriginalPrice = 3000, FinalPrice = 3000, DiscountApplied = 0, IsPaid = false, IsValid = true });
            Appointments.Add(new Appointment { Id = _nextAppointmentId++, Date = DateTime.Today.AddDays(-2), Time = "16:00", UserId = 5, MasterId = 3, ServiceId = 4, OriginalPrice = 2000, FinalPrice = 2000, DiscountApplied = 0, IsPaid = true, IsValid = true });
        }

        public static void ClearAll()
        {
            Users.Clear();
            Services.Clear();
            Appointments.Clear();
            Promocodes.Clear();
            MasterServices.Clear();
            _nextUserId = 1;
            _nextServiceId = 1;
            _nextAppointmentId = 1;
            _nextPromocodeId = 1;
        }

        // ==================== CRUD ОПЕРАЦИИ ====================

        public static User AddUser(User user)
        {
            user.Id = _nextUserId++;
            user.RegistrationDate = DateTime.Now;
            Users.Add(user);
            return user;
        }

        public static User GetUserById(int id) => Users.FirstOrDefault(u => u.Id == id);
        public static User GetUserByEmail(string email) => Users.FirstOrDefault(u => u.Email == email);
        public static User GetUserByPhone(string phone) => Users.FirstOrDefault(u => u.Phone == phone);
        public static List<User> GetAllUsers() => Users.ToList();
        public static List<User> GetUsersByRole(string role) => Users.Where(u => u.Role == role).ToList();

        public static bool UpdateUser(int id, User updatedUser)
        {
            var user = GetUserById(id);
            if (user == null) return false;
            if (updatedUser.Name != null) user.Name = updatedUser.Name;
            if (updatedUser.Email != null) user.Email = updatedUser.Email;
            if (updatedUser.Phone != null) user.Phone = updatedUser.Phone;
            if (updatedUser.Role != null) user.Role = updatedUser.Role;
            if (updatedUser.Password != null) user.Password = updatedUser.Password;
            user.MasterType = updatedUser.MasterType;
            return true;
        }

        public static bool DeleteUser(int id)
        {
            var user = GetUserById(id);
            if (user == null) return false;
            Users.Remove(user);
            if (user.Role == "master")
            {
                MasterServices.RemoveAll(ms => ms.MasterId == id);
            }
            return true;
        }

        public static Service AddService(Service service)
        {
            service.Id = _nextServiceId++;
            Services.Add(service);
            return service;
        }

        public static Service GetServiceById(int id) => Services.FirstOrDefault(s => s.Id == id);
        public static List<Service> GetAllServices() => Services.ToList();
        public static List<Service> GetServicesByCategory(string category) => Services.Where(s => s.Category == category).ToList();

        public static List<Service> GetServicesByMaster(int masterId)
        {
            var serviceIds = MasterServices.Where(ms => ms.MasterId == masterId).Select(ms => ms.ServiceId).ToList();
            return Services.Where(s => serviceIds.Contains(s.Id)).ToList();
        }

        public static bool UpdateService(int id, Service updatedService)
        {
            var service = GetServiceById(id);
            if (service == null) return false;
            if (updatedService.Name != null) service.Name = updatedService.Name;
            if (updatedService.Category != null) service.Category = updatedService.Category;
            service.Price = updatedService.Price;
            service.Duration = updatedService.Duration;
            return true;
        }

        public static bool DeleteService(int id)
        {
            var service = GetServiceById(id);
            if (service == null) return false;
            Services.Remove(service);
            MasterServices.RemoveAll(ms => ms.ServiceId == id);
            return true;
        }

        public static Appointment AddAppointment(Appointment appointment)
        {
            appointment.Id = _nextAppointmentId++;
            Appointments.Add(appointment);
            return appointment;
        }

        public static Appointment GetAppointmentById(int id) => Appointments.FirstOrDefault(a => a.Id == id);
        public static List<Appointment> GetAllAppointments() => Appointments.ToList();
        public static List<Appointment> GetAppointmentsByDate(DateTime date) => Appointments.Where(a => a.Date.Date == date.Date).ToList();
        public static List<Appointment> GetAppointmentsByUser(int userId) => Appointments.Where(a => a.UserId == userId).ToList();
        public static List<Appointment> GetAppointmentsByMaster(int masterId) => Appointments.Where(a => a.MasterId == masterId).ToList();
        public static List<Appointment> GetAppointmentsByService(int serviceId) => Appointments.Where(a => a.ServiceId == serviceId).ToList();
        public static List<Appointment> GetPaidAppointments() => Appointments.Where(a => a.IsPaid).ToList();
        public static List<Appointment> GetUnpaidAppointments() => Appointments.Where(a => !a.IsPaid).ToList();

        public static bool UpdateAppointment(int id, Appointment updatedAppointment)
        {
            var appointment = GetAppointmentById(id);
            if (appointment == null) return false;
            appointment.Date = updatedAppointment.Date;
            if (updatedAppointment.Time != null) appointment.Time = updatedAppointment.Time;
            appointment.MasterId = updatedAppointment.MasterId;
            appointment.ServiceId = updatedAppointment.ServiceId;
            appointment.FinalPrice = updatedAppointment.FinalPrice;
            appointment.IsPaid = updatedAppointment.IsPaid;
            return true;
        }

        public static bool DeleteAppointment(int id)
        {
            var appointment = GetAppointmentById(id);
            if (appointment == null) return false;
            Appointments.Remove(appointment);
            return true;
        }

        public static bool PayAppointment(int id)
        {
            var appointment = GetAppointmentById(id);
            if (appointment == null) return false;
            appointment.IsPaid = true;
            return true;
        }

        public static Promocode AddPromocode(Promocode promocode)
        {
            promocode.Id = _nextPromocodeId++;
            Promocodes.Add(promocode);
            return promocode;
        }

        public static Promocode GetPromocodeById(int id) => Promocodes.FirstOrDefault(p => p.Id == id);
        public static Promocode GetPromocodeByCode(string code) => Promocodes.FirstOrDefault(p => p.Code == code);
        public static List<Promocode> GetAllPromocodes() => Promocodes.ToList();
        public static List<Promocode> GetActivePromocodes() => Promocodes.Where(p => p.ExpiryDate >= DateTime.Today).ToList();
        public static List<Promocode> GetPromocodesByService(int serviceId) => Promocodes.Where(p => p.ServiceId == serviceId).ToList();

        public static bool DeletePromocode(int id)
        {
            var promocode = GetPromocodeById(id);
            if (promocode == null) return false;
            Promocodes.Remove(promocode);
            return true;
        }

        public static bool AddMasterService(int masterId, int serviceId)
        {
            if (MasterServices.Any(ms => ms.MasterId == masterId && ms.ServiceId == serviceId))
                return false;
            MasterServices.Add(new MasterServiceLink { MasterId = masterId, ServiceId = serviceId });
            return true;
        }

        public static bool RemoveMasterService(int masterId, int serviceId)
        {
            var link = MasterServices.FirstOrDefault(ms => ms.MasterId == masterId && ms.ServiceId == serviceId);
            if (link == null) return false;
            MasterServices.Remove(link);
            return true;
        }

        public static List<int> GetMasterServiceIds(int masterId)
        {
            return MasterServices.Where(ms => ms.MasterId == masterId).Select(ms => ms.ServiceId).ToList();
        }

        public static int GetRevenueByDateRange(DateTime start, DateTime end)
        {
            return Appointments.Where(a => a.Date.Date >= start.Date && a.Date.Date <= end.Date && a.IsPaid).Sum(a => a.FinalPrice);
        }

        public static int GetDailyRevenue(DateTime date)
        {
            return Appointments.Where(a => a.Date.Date == date.Date && a.IsPaid).Sum(a => a.FinalPrice);
        }

        public static int GetWeeklyRevenue(DateTime date)
        {
            var start = GetStartOfWeek(date);
            var end = start.AddDays(7);
            return GetRevenueByDateRange(start, end);
        }

        public static int GetMonthlyRevenue(int year, int month)
        {
            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1);
            return GetRevenueByDateRange(start, end);
        }

        public static int GetMasterRevenue(int masterId, DateTime start, DateTime end)
        {
            return Appointments.Where(a => a.MasterId == masterId && a.Date.Date >= start.Date && a.Date.Date <= end.Date && a.IsPaid).Sum(a => a.FinalPrice);
        }

        public static int CalculateDiscount(int originalPrice, int discountPercent)
        {
            if (discountPercent < 0) return 0;
            if (discountPercent > 100) discountPercent = 100;
            return originalPrice * discountPercent / 100;
        }

        public static int ApplyPromocode(int originalPrice, Promocode promocode)
        {
            if (promocode == null || !promocode.IsActive) return originalPrice;
            var discount = CalculateDiscount(originalPrice, promocode.DiscountPercent);
            return originalPrice - discount;
        }

        public static bool IsValidTime(string time)
        {
            if (string.IsNullOrEmpty(time)) return false;
            if (!TimeSpan.TryParse(time, out var ts)) return false;
            return ts.TotalHours >= 8 && ts.TotalHours <= 23;
        }

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrEmpty(email)) return false;
            return email.Contains("@") && email.Contains(".");
        }

        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrEmpty(phone)) return false;
            var digits = new string(phone.Where(char.IsDigit).ToArray());
            return digits.Length >= 10 && digits.Length <= 12;
        }

        public static int GetTotalUsersCount() => Users.Count;
        public static int GetMastersCount() => Users.Count(u => u.Role == "master");
        public static int GetClientsCount() => Users.Count(u => u.Role == "client");
        public static int GetTotalServicesCount() => Services.Count;
        public static int GetTotalAppointmentsCount() => Appointments.Count;
        public static int GetTotalPaidAppointmentsCount() => Appointments.Count(a => a.IsPaid);
        public static int GetTotalRevenue() => Appointments.Where(a => a.IsPaid).Sum(a => a.FinalPrice);

        public static Service GetMostPopularService()
        {
            if (Appointments.Count == 0) return null;
            var serviceCounts = Appointments.GroupBy(a => a.ServiceId)
                .Select(g => new { ServiceId = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .FirstOrDefault();
            if (serviceCounts == null) return null;
            return GetServiceById(serviceCounts.ServiceId);
        }

        public static User GetBestMaster()
        {
            if (Appointments.Count == 0) return null;
            var masterRevenue = Appointments.Where(a => a.IsPaid)
                .GroupBy(a => a.MasterId)
                .Select(g => new { MasterId = g.Key, Revenue = g.Sum(a => a.FinalPrice) })
                .OrderByDescending(x => x.Revenue)
                .FirstOrDefault();
            if (masterRevenue == null) return null;
            return GetUserById(masterRevenue.MasterId);
        }

        public static User GetMostActiveClient()
        {
            if (Appointments.Count == 0) return null;
            var clientVisits = Appointments.GroupBy(a => a.UserId)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .FirstOrDefault();
            if (clientVisits == null) return null;
            return GetUserById(clientVisits.UserId);
        }

        private static DateTime GetStartOfWeek(DateTime date)
        {
            int diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
            return date.AddDays(-diff).Date;
        }
    }
}