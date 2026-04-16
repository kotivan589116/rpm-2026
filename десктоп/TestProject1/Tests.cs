// SimpleTests.cs
using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Barbar.Tests
{
    [TestClass]
    [DoNotParallelize]
    public class SimpleTests
    {
        [TestInitialize]
        public void Setup()
        {
            TestDb.Initialize();
        }

        [TestCleanup]
        public void Cleanup()
        {
            TestDb.ClearAll();
        }

        // ==================== ТЕСТЫ ПОЛЬЗОВАТЕЛЕЙ ====================

        [TestMethod]
        public void Test_AddUser()
        {
            var user = new User { Name = "Новый", Email = "new@test.com", Phone = "79991112233", Role = "client", Password = "pass123" };
            var saved = TestDb.AddUser(user);

            Assert.IsTrue(saved.Id > 0);
            Assert.AreEqual("Новый", saved.Name);
            Assert.AreEqual(6, TestDb.GetAllUsers().Count);
        }

        [TestMethod]
        public void Test_AddUserWithSpecialChars()
        {
            var user = new User { Name = "Тест!@#$%", Email = "test!@#$%@test.com", Phone = "+7(999)123-45-67", Role = "client", Password = "P@ssw0rd!" };
            var saved = TestDb.AddUser(user);

            StringAssert.Contains(saved.Name, "!@#$%");
            StringAssert.Contains(saved.Email, "!@#$%");
        }

        [TestMethod]
        public void Test_AddUserWithMaxLength()
        {
            var user = new User { Name = new string('A', 255), Email = new string('B', 240) + "@test.com", Phone = new string('9', 20), Role = "client", Password = new string('C', 100) };
            var saved = TestDb.AddUser(user);

            Assert.AreEqual(255, saved.Name.Length);
            Assert.AreEqual(240 + 9, saved.Email.Length);
        }

        [TestMethod]
        public void Test_AddUserWithEmptyName_ShouldWork()
        {
            var user = new User { Name = "", Email = "empty@test.com", Phone = "79991112233", Role = "client", Password = "pass123" };
            var saved = TestDb.AddUser(user);

            Assert.AreEqual("", saved.Name);
        }

        [TestMethod]
        public void Test_AddUserWithNullName_ShouldWork()
        {
            var user = new User { Name = null, Email = "null@test.com", Phone = "79991112233", Role = "client", Password = "pass123" };
            var saved = TestDb.AddUser(user);

            Assert.IsNull(saved.Name);
        }

        [TestMethod]
        public void Test_GetUserById()
        {
            var user = TestDb.GetUserById(1);

            Assert.IsNotNull(user);
            Assert.AreEqual("Админ", user.Name);
        }

        [TestMethod]
        public void Test_GetUserByInvalidId_ReturnsNull()
        {
            var user = TestDb.GetUserById(999);

            Assert.IsNull(user);
        }

        [TestMethod]
        public void Test_GetUserByEmail()
        {
            var user = TestDb.GetUserByEmail("anna@test.com");

            Assert.IsNotNull(user);
            Assert.AreEqual("Клиент Анна", user.Name);
        }

        [TestMethod]
        public void Test_GetUserByInvalidEmail_ReturnsNull()
        {
            var user = TestDb.GetUserByEmail("notfound@test.com");

            Assert.IsNull(user);
        }

        [TestMethod]
        public void Test_GetUserByPhone()
        {
            var user = TestDb.GetUserByPhone("79990000005");

            Assert.IsNotNull(user);
            Assert.AreEqual("Клиент Олег", user.Name);
        }

        [TestMethod]
        public void Test_GetUsersByRole()
        {
            var admins = TestDb.GetUsersByRole("admin");
            var masters = TestDb.GetUsersByRole("master");
            var clients = TestDb.GetUsersByRole("client");

            Assert.AreEqual(1, admins.Count);
            Assert.AreEqual(2, masters.Count);
            Assert.AreEqual(2, clients.Count);
        }

        [TestMethod]
        public void Test_UpdateUser()
        {
            var updated = new User { Name = "Обновлен", Email = "updated@test.com", Phone = "79991111111", Role = "admin", Password = "newpass", MasterType = "Новый тип" };
            var result = TestDb.UpdateUser(1, updated);

            Assert.IsTrue(result);
            var user = TestDb.GetUserById(1);
            Assert.AreEqual("Обновлен", user.Name);
            Assert.AreEqual("updated@test.com", user.Email);
        }

        [TestMethod]
        public void Test_UpdateNonExistentUser_ReturnsFalse()
        {
            var updated = new User { Name = "Обновлен" };
            var result = TestDb.UpdateUser(999, updated);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Test_DeleteUser()
        {
            var result = TestDb.DeleteUser(4);

            Assert.IsTrue(result);
            Assert.IsNull(TestDb.GetUserById(4));
            Assert.AreEqual(4, TestDb.GetAllUsers().Count);
        }

        [TestMethod]
        public void Test_DeleteMaster_RemovesMasterServices()
        {
            var beforeCount = TestDb.MasterServices.Count(ms => ms.MasterId == 2);
            Assert.AreEqual(2, beforeCount);

            var result = TestDb.DeleteUser(2);

            Assert.IsTrue(result);
            Assert.AreEqual(0, TestDb.MasterServices.Count(ms => ms.MasterId == 2));
        }

        [TestMethod]
        public void Test_DeleteNonExistentUser_ReturnsFalse()
        {
            var result = TestDb.DeleteUser(999);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Test_GetAllUsers()
        {
            var users = TestDb.GetAllUsers();

            Assert.AreEqual(5, users.Count);
        }

        // ==================== ТЕСТЫ УСЛУГ ====================

        [TestMethod]
        public void Test_AddService()
        {
            var service = new Service { Name = "Новая услуга", Category = "Новая", Price = 1000, Duration = 30 };
            var saved = TestDb.AddService(service);

            Assert.IsTrue(saved.Id > 0);
            Assert.AreEqual("Новая услуга", saved.Name);
            Assert.AreEqual(6, TestDb.GetAllServices().Count);
        }

        [TestMethod]
        public void Test_AddServiceWithZeroPrice()
        {
            var service = new Service { Name = "Бесплатно", Category = "Акция", Price = 0, Duration = 15 };
            var saved = TestDb.AddService(service);

            Assert.AreEqual(0, saved.Price);
        }

        [TestMethod]
        public void Test_AddServiceWithNegativePrice_ShouldWork()
        {
            var service = new Service { Name = "Отрицательная цена", Category = "Тест", Price = -100, Duration = 30 };
            var saved = TestDb.AddService(service);

            Assert.AreEqual(-100, saved.Price);
        }

        [TestMethod]
        public void Test_AddServiceWithMaxPrice()
        {
            var service = new Service { Name = "Макс", Category = "Тест", Price = int.MaxValue, Duration = 60 };
            var saved = TestDb.AddService(service);

            Assert.AreEqual(int.MaxValue, saved.Price);
        }

        [TestMethod]
        public void Test_AddServiceWithZeroDuration()
        {
            var service = new Service { Name = "Мгновенно", Category = "Тест", Price = 500, Duration = 0 };
            var saved = TestDb.AddService(service);

            Assert.AreEqual(0, saved.Duration);
        }

        [TestMethod]
        public void Test_AddServiceWithEmptyName()
        {
            var service = new Service { Name = "", Category = "Тест", Price = 500, Duration = 30 };
            var saved = TestDb.AddService(service);

            Assert.AreEqual("", saved.Name);
        }

        [TestMethod]
        public void Test_AddServiceWithNullCategory()
        {
            var service = new Service { Name = "Без категории", Category = null, Price = 500, Duration = 30 };
            var saved = TestDb.AddService(service);

            Assert.IsNull(saved.Category);
        }

        [TestMethod]
        public void Test_GetServiceById()
        {
            var service = TestDb.GetServiceById(1);

            Assert.IsNotNull(service);
            Assert.AreEqual("Мужская стрижка", service.Name);
        }

        [TestMethod]
        public void Test_GetServiceByInvalidId_ReturnsNull()
        {
            var service = TestDb.GetServiceById(999);

            Assert.IsNull(service);
        }

        [TestMethod]
        public void Test_GetServicesByCategory()
        {
            var barberServices = TestDb.GetServicesByCategory("Барбер");

            Assert.AreEqual(2, barberServices.Count);
            foreach (var s in barberServices)
            {
                Assert.AreEqual("Барбер", s.Category);
            }
        }

        [TestMethod]
        public void Test_GetServicesByMaster()
        {
            var services = TestDb.GetServicesByMaster(2);

            Assert.AreEqual(2, services.Count);
            Assert.IsTrue(services.Any(s => s.Id == 1));
            Assert.IsTrue(services.Any(s => s.Id == 2));
        }

        [TestMethod]
        public void Test_GetServicesByMasterWithNoServices_ReturnsEmpty()
        {
            var services = TestDb.GetServicesByMaster(999);

            Assert.AreEqual(0, services.Count);
        }

        [TestMethod]
        public void Test_UpdateService()
        {
            var updated = new Service { Name = "Обновленная", Category = "Новая категория", Price = 2000, Duration = 90 };
            var result = TestDb.UpdateService(1, updated);

            Assert.IsTrue(result);
            var service = TestDb.GetServiceById(1);
            Assert.AreEqual("Обновленная", service.Name);
            Assert.AreEqual(2000, service.Price);
        }

        [TestMethod]
        public void Test_UpdateNonExistentService_ReturnsFalse()
        {
            var updated = new Service { Name = "Обновленная" };
            var result = TestDb.UpdateService(999, updated);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Test_DeleteService()
        {
            var result = TestDb.DeleteService(1);

            Assert.IsTrue(result);
            Assert.IsNull(TestDb.GetServiceById(1));
            Assert.AreEqual(4, TestDb.GetAllServices().Count);
        }

        [TestMethod]
        public void Test_DeleteService_RemovesMasterServiceLinks()
        {
            var beforeCount = TestDb.MasterServices.Count(ms => ms.ServiceId == 1);
            Assert.AreEqual(1, beforeCount);

            TestDb.DeleteService(1);

            Assert.AreEqual(0, TestDb.MasterServices.Count(ms => ms.ServiceId == 1));
        }

        [TestMethod]
        public void Test_DeleteNonExistentService_ReturnsFalse()
        {
            var result = TestDb.DeleteService(999);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Test_GetAllServices()
        {
            var services = TestDb.GetAllServices();

            Assert.AreEqual(5, services.Count);
        }

        // ==================== ТЕСТЫ ЗАПИСЕЙ ====================

        [TestMethod]
        public void Test_AddAppointment()
        {
            var appointment = new Appointment { Date = DateTime.Today.AddDays(3), Time = "15:00", UserId = 4, MasterId = 2, ServiceId = 1, OriginalPrice = 1500, FinalPrice = 1500, IsPaid = false, IsValid = true };
            var saved = TestDb.AddAppointment(appointment);

            Assert.IsTrue(saved.Id > 0);
            Assert.AreEqual(5, TestDb.GetAllAppointments().Count);
        }

        [TestMethod]
        public void Test_AddAppointmentWithPromocode()
        {
            var appointment = new Appointment { Date = DateTime.Today.AddDays(3), Time = "15:00", UserId = 4, MasterId = 2, ServiceId = 1, OriginalPrice = 1500, FinalPrice = 1350, DiscountApplied = 150, IsPaid = false, PromocodeUsed = "DISCOUNT10", IsValid = true };
            var saved = TestDb.AddAppointment(appointment);

            Assert.AreEqual(1350, saved.FinalPrice);
            Assert.AreEqual(150, saved.DiscountApplied);
            Assert.AreEqual("DISCOUNT10", saved.PromocodeUsed);
        }

        [TestMethod]
        public void Test_AddAppointmentWithPastDate()
        {
            var appointment = new Appointment { Date = DateTime.Today.AddDays(-10), Time = "10:00", UserId = 4, MasterId = 2, ServiceId = 1, OriginalPrice = 1500, FinalPrice = 1500, IsPaid = true, IsValid = true };
            var saved = TestDb.AddAppointment(appointment);

            Assert.IsTrue(saved.Date < DateTime.Today);
        }

        [TestMethod]
        public void Test_AddAppointmentWithFutureDate()
        {
            var appointment = new Appointment { Date = DateTime.Today.AddMonths(6), Time = "10:00", UserId = 4, MasterId = 2, ServiceId = 1, OriginalPrice = 1500, FinalPrice = 1500, IsPaid = false, IsValid = true };
            var saved = TestDb.AddAppointment(appointment);

            Assert.IsTrue(saved.Date > DateTime.Today);
        }

        [TestMethod]
        public void Test_AddAppointmentWithInvalidTime()
        {
            var appointment = new Appointment { Date = DateTime.Today.AddDays(1), Time = "25:00", UserId = 4, MasterId = 2, ServiceId = 1, OriginalPrice = 1500, FinalPrice = 1500, IsPaid = false, IsValid = true };
            var saved = TestDb.AddAppointment(appointment);

            Assert.AreEqual("25:00", saved.Time);
        }

        [TestMethod]
        public void Test_GetAppointmentById()
        {
            var appointment = TestDb.GetAppointmentById(1);

            Assert.IsNotNull(appointment);
            Assert.AreEqual(1, appointment.Id);
        }

        [TestMethod]
        public void Test_GetAppointmentByInvalidId_ReturnsNull()
        {
            var appointment = TestDb.GetAppointmentById(999);

            Assert.IsNull(appointment);
        }

        [TestMethod]
        public void Test_GetAppointmentsByDate()
        {
            var appointments = TestDb.GetAppointmentsByDate(DateTime.Today.AddDays(1));

            Assert.AreEqual(2, appointments.Count);
        }

        [TestMethod]
        public void Test_GetAppointmentsByDateWithNoRecords_ReturnsEmpty()
        {
            var appointments = TestDb.GetAppointmentsByDate(DateTime.Today.AddDays(100));

            Assert.AreEqual(0, appointments.Count);
        }

        [TestMethod]
        public void Test_GetAppointmentsByUser()
        {
            var appointments = TestDb.GetAppointmentsByUser(4);

            Assert.AreEqual(2, appointments.Count);
        }

        [TestMethod]
        public void Test_GetAppointmentsByMaster()
        {
            var appointments = TestDb.GetAppointmentsByMaster(2);

            Assert.AreEqual(2, appointments.Count);
        }

        [TestMethod]
        public void Test_GetAppointmentsByService()
        {
            var appointments = TestDb.GetAppointmentsByService(1);

            Assert.AreEqual(1, appointments.Count);
        }

        [TestMethod]
        public void Test_GetPaidAppointments()
        {
            var paid = TestDb.GetPaidAppointments();

            Assert.AreEqual(2, paid.Count);
            foreach (var a in paid)
            {
                Assert.IsTrue(a.IsPaid);
            }
        }

        [TestMethod]
        public void Test_GetUnpaidAppointments()
        {
            var unpaid = TestDb.GetUnpaidAppointments();

            Assert.AreEqual(2, unpaid.Count);
            foreach (var a in unpaid)
            {
                Assert.IsFalse(a.IsPaid);
            }
        }

        [TestMethod]
        public void Test_UpdateAppointment()
        {
            var updated = new Appointment { Date = DateTime.Today.AddDays(5), Time = "20:00", MasterId = 3, ServiceId = 3, FinalPrice = 3000, IsPaid = true };
            var result = TestDb.UpdateAppointment(1, updated);

            Assert.IsTrue(result);
            var appointment = TestDb.GetAppointmentById(1);
            Assert.AreEqual(DateTime.Today.AddDays(5).Date, appointment.Date.Date);
            Assert.AreEqual("20:00", appointment.Time);
            Assert.AreEqual(3, appointment.MasterId);
        }

        [TestMethod]
        public void Test_UpdateNonExistentAppointment_ReturnsFalse()
        {
            var updated = new Appointment { Date = DateTime.Today };
            var result = TestDb.UpdateAppointment(999, updated);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Test_DeleteAppointment()
        {
            var result = TestDb.DeleteAppointment(1);

            Assert.IsTrue(result);
            Assert.IsNull(TestDb.GetAppointmentById(1));
            Assert.AreEqual(3, TestDb.GetAllAppointments().Count);
        }

        [TestMethod]
        public void Test_DeleteNonExistentAppointment_ReturnsFalse()
        {
            var result = TestDb.DeleteAppointment(999);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Test_PayAppointment()
        {
            var result = TestDb.PayAppointment(1);

            Assert.IsTrue(result);
            var appointment = TestDb.GetAppointmentById(1);
            Assert.IsTrue(appointment.IsPaid);
        }

        [TestMethod]
        public void Test_PayAlreadyPaidAppointment_ShouldWork()
        {
            TestDb.PayAppointment(2);
            var appointment = TestDb.GetAppointmentById(2);

            Assert.IsTrue(appointment.IsPaid);
        }

        [TestMethod]
        public void Test_PayNonExistentAppointment_ReturnsFalse()
        {
            var result = TestDb.PayAppointment(999);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Test_GetAllAppointments()
        {
            var appointments = TestDb.GetAllAppointments();

            Assert.AreEqual(4, appointments.Count);
        }

        // ==================== ТЕСТЫ ПРОМОКОДОВ ====================

        [TestMethod]
        public void Test_AddPromocode()
        {
            var promocode = new Promocode { Code = "NEWCODE", DiscountPercent = 15, ExpiryDate = DateTime.Now.AddMonths(2) };
            var saved = TestDb.AddPromocode(promocode);

            Assert.IsTrue(saved.Id > 0);
            Assert.AreEqual("NEWCODE", saved.Code);
            Assert.AreEqual(5, TestDb.GetAllPromocodes().Count);
        }

        [TestMethod]
        public void Test_AddPromocodeWithSpecialChars()
        {
            var promocode = new Promocode { Code = "CODE!@#$%", DiscountPercent = 10, ExpiryDate = DateTime.Now.AddMonths(1) };
            var saved = TestDb.AddPromocode(promocode);

            StringAssert.Contains(saved.Code, "!@#$%");
        }

        [TestMethod]
        public void Test_AddPromocodeWithMinDiscount()
        {
            var promocode = new Promocode { Code = "MIN", DiscountPercent = 1, ExpiryDate = DateTime.Now.AddMonths(1) };
            var saved = TestDb.AddPromocode(promocode);

            Assert.AreEqual(1, saved.DiscountPercent);
        }

        [TestMethod]
        public void Test_AddPromocodeWithMaxDiscount()
        {
            var promocode = new Promocode { Code = "MAX", DiscountPercent = 100, ExpiryDate = DateTime.Now.AddMonths(1) };
            var saved = TestDb.AddPromocode(promocode);

            Assert.AreEqual(100, saved.DiscountPercent);
        }

        [TestMethod]
        public void Test_AddPromocodeWithDiscountZero()
        {
            var promocode = new Promocode { Code = "ZERO", DiscountPercent = 0, ExpiryDate = DateTime.Now.AddMonths(1) };
            var saved = TestDb.AddPromocode(promocode);

            Assert.AreEqual(0, saved.DiscountPercent);
        }

        [TestMethod]
        public void Test_AddPromocodeWithNegativeDiscount()
        {
            var promocode = new Promocode { Code = "NEG", DiscountPercent = -10, ExpiryDate = DateTime.Now.AddMonths(1) };
            var saved = TestDb.AddPromocode(promocode);

            Assert.AreEqual(-10, saved.DiscountPercent);
        }

        [TestMethod]
        public void Test_AddPromocodeWithExpiredDate()
        {
            var promocode = new Promocode { Code = "EXPIREDNEW", DiscountPercent = 10, ExpiryDate = DateTime.Now.AddDays(-5) };
            var saved = TestDb.AddPromocode(promocode);

            Assert.IsFalse(saved.IsActive);
        }

        [TestMethod]
        public void Test_AddPromocodeWithFutureDate()
        {
            var promocode = new Promocode { Code = "FUTURE", DiscountPercent = 10, ExpiryDate = DateTime.Now.AddYears(1) };
            var saved = TestDb.AddPromocode(promocode);

            Assert.IsTrue(saved.IsActive);
        }

        [TestMethod]
        public void Test_AddPromocodeForSpecificService()
        {
            var promocode = new Promocode { Code = "SPECIFIC", DiscountPercent = 20, ExpiryDate = DateTime.Now.AddMonths(1), ServiceId = 1 };
            var saved = TestDb.AddPromocode(promocode);

            Assert.AreEqual(1, saved.ServiceId);
            Assert.IsNull(saved.Specialty);
        }

        [TestMethod]
        public void Test_AddPromocodeForSpecialty()
        {
            var promocode = new Promocode { Code = "SPECIALTY", DiscountPercent = 20, ExpiryDate = DateTime.Now.AddMonths(1), Specialty = "Барбер" };
            var saved = TestDb.AddPromocode(promocode);

            Assert.AreEqual("Барбер", saved.Specialty);
            Assert.IsNull(saved.ServiceId);
        }

        [TestMethod]
        public void Test_GetPromocodeById()
        {
            var promocode = TestDb.GetPromocodeById(1);

            Assert.IsNotNull(promocode);
            Assert.AreEqual("DISCOUNT10", promocode.Code);
        }

        [TestMethod]
        public void Test_GetPromocodeByInvalidId_ReturnsNull()
        {
            var promocode = TestDb.GetPromocodeById(999);

            Assert.IsNull(promocode);
        }

        [TestMethod]
        public void Test_GetPromocodeByCode()
        {
            var promocode = TestDb.GetPromocodeByCode("BARBER20");

            Assert.IsNotNull(promocode);
            Assert.AreEqual(20, promocode.DiscountPercent);
        }

        [TestMethod]
        public void Test_GetPromocodeByInvalidCode_ReturnsNull()
        {
            var promocode = TestDb.GetPromocodeByCode("NOTFOUND");

            Assert.IsNull(promocode);
        }

        [TestMethod]
        public void Test_GetActivePromocodes()
        {
            var active = TestDb.GetActivePromocodes();

            Assert.AreEqual(3, active.Count);
            foreach (var p in active)
            {
                Assert.IsTrue(p.IsActive);
            }
        }

        [TestMethod]
        public void Test_GetPromocodesByService()
        {
            var promocodes = TestDb.GetPromocodesByService(1);

            Assert.AreEqual(1, promocodes.Count);
            Assert.AreEqual("DISCOUNT10", promocodes.First().Code);
        }

        [TestMethod]
        public void Test_DeletePromocode()
        {
            var result = TestDb.DeletePromocode(1);

            Assert.IsTrue(result);
            Assert.IsNull(TestDb.GetPromocodeById(1));
            Assert.AreEqual(3, TestDb.GetAllPromocodes().Count);
        }

        [TestMethod]
        public void Test_DeleteNonExistentPromocode_ReturnsFalse()
        {
            var result = TestDb.DeletePromocode(999);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Test_GetAllPromocodes()
        {
            var promocodes = TestDb.GetAllPromocodes();

            Assert.AreEqual(4, promocodes.Count);
        }

        // ==================== ТЕСТЫ МАСТЕР-УСЛУГ ====================

        [TestMethod]
        public void Test_AddMasterService()
        {
            var result = TestDb.AddMasterService(2, 5);

            Assert.IsTrue(result);
            var ids = TestDb.GetMasterServiceIds(2);
            Assert.IsTrue(ids.Contains(5), "Service ID 5 should be in master services");
        }

        [TestMethod]
        public void Test_AddDuplicateMasterService_ReturnsFalse()
        {
            var result = TestDb.AddMasterService(2, 1);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Test_RemoveMasterService()
        {
            var result = TestDb.RemoveMasterService(2, 1);

            Assert.IsTrue(result);
            var ids = TestDb.GetMasterServiceIds(2);
            Assert.IsFalse(ids.Contains(1), "Service ID 1 should be removed from master services");
        }

        [TestMethod]
        public void Test_RemoveNonExistentMasterService_ReturnsFalse()
        {
            var result = TestDb.RemoveMasterService(999, 999);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Test_GetMasterServiceIds()
        {
            var ids = TestDb.GetMasterServiceIds(2);

            Assert.AreEqual(2, ids.Count);
            Assert.IsTrue(ids.Contains(1));
            Assert.IsTrue(ids.Contains(2));
        }

        [TestMethod]
        public void Test_GetMasterServiceIdsForInvalidMaster_ReturnsEmpty()
        {
            var ids = TestDb.GetMasterServiceIds(999);

            Assert.AreEqual(0, ids.Count);
        }

        // ==================== ТЕСТЫ РАСЧЕТА СКИДОК ====================

        [DataTestMethod]
        [DataRow(1000, 10, 100)]
        [DataRow(1500, 20, 300)]
        [DataRow(2000, 25, 500)]
        [DataRow(500, 5, 25)]
        [DataRow(10000, 50, 5000)]
        [DataRow(1000, 0, 0)]
        [DataRow(1000, 100, 1000)]
        public void Test_CalculateDiscount(int price, int percent, int expected)
        {
            var result = TestDb.CalculateDiscount(price, percent);

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Test_CalculateDiscountWithNegativePercent_ReturnsZero()
        {
            var result = TestDb.CalculateDiscount(1000, -10);

            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void Test_CalculateDiscountWithPercentOver100_CapsAt100()
        {
            var result = TestDb.CalculateDiscount(1000, 150);

            Assert.AreEqual(1000, result);
        }

        [TestMethod]
        public void Test_ApplyPromocode()
        {
            var promocode = TestDb.GetPromocodeByCode("DISCOUNT10");
            var finalPrice = TestDb.ApplyPromocode(1000, promocode);

            Assert.AreEqual(900, finalPrice);
        }

        [TestMethod]
        public void Test_ApplyPromocodeWithNull_ReturnsOriginal()
        {
            var finalPrice = TestDb.ApplyPromocode(1000, null);

            Assert.AreEqual(1000, finalPrice);
        }

        [TestMethod]
        public void Test_ApplyExpiredPromocode_ReturnsOriginal()
        {
            var expiredPromocode = TestDb.GetPromocodeByCode("EXPIRED");
            var finalPrice = TestDb.ApplyPromocode(1000, expiredPromocode);

            Assert.AreEqual(1000, finalPrice);
        }

        // ==================== ТЕСТЫ ВЫРУЧКИ ====================

        [TestMethod]
        public void Test_GetRevenueByDateRange()
        {
            var start = DateTime.Today.AddDays(-5);
            var end = DateTime.Today.AddDays(5);
            var revenue = TestDb.GetRevenueByDateRange(start, end);

            Assert.AreEqual(900 + 2000, revenue);
        }

        [TestMethod]
        public void Test_GetRevenueByDateRange_EmptyRange_ReturnsZero()
        {
            var start = DateTime.Today.AddDays(100);
            var end = DateTime.Today.AddDays(200);
            var revenue = TestDb.GetRevenueByDateRange(start, end);

            Assert.AreEqual(0, revenue);
        }

        [TestMethod]
        public void Test_GetDailyRevenue()
        {
            var revenue = TestDb.GetDailyRevenue(DateTime.Today.AddDays(1));

            Assert.AreEqual(900, revenue);
        }

        [TestMethod]
        public void Test_GetDailyRevenue_NoAppointments_ReturnsZero()
        {
            var revenue = TestDb.GetDailyRevenue(DateTime.Today.AddDays(100));

            Assert.AreEqual(0, revenue);
        }

        [TestMethod]
        public void Test_GetWeeklyRevenue()
        {
            var revenue = TestDb.GetWeeklyRevenue(DateTime.Today);

            Assert.AreEqual(900 + 2000, revenue);
        }

        [TestMethod]
        public void Test_GetMonthlyRevenue()
        {
            var revenue = TestDb.GetMonthlyRevenue(DateTime.Today.Year, DateTime.Today.Month);

            Assert.AreEqual(900 + 2000, revenue);
        }

        [TestMethod]
        public void Test_GetMasterRevenue()
        {
            var start = DateTime.Today.AddDays(-5);
            var end = DateTime.Today.AddDays(5);
            var revenue = TestDb.GetMasterRevenue(2, start, end);

            Assert.AreEqual(900, revenue);
        }

        [TestMethod]
        public void Test_GetMasterRevenue_NoAppointments_ReturnsZero()
        {
            var revenue = TestDb.GetMasterRevenue(999, DateTime.Today.AddDays(-10), DateTime.Today.AddDays(10));

            Assert.AreEqual(0, revenue);
        }

        // ==================== ТЕСТЫ ВАЛИДАЦИИ ====================

        [DataTestMethod]
        [DataRow("08:00", true)]
        [DataRow("12:00", true)]
        [DataRow("23:00", true)]
        [DataRow("07:59", false)]
        [DataRow("23:01", false)]
        [DataRow("", false)]
        [DataRow(null, false)]
        [DataRow("invalid", false)]
        public void Test_IsValidTime(string time, bool expected)
        {
            var result = TestDb.IsValidTime(time);

            Assert.AreEqual(expected, result);
        }

        [DataTestMethod]
        [DataRow("test@example.com", true)]
        [DataRow("user@domain.ru", true)]
        [DataRow("name@domain.co.uk", true)]
        [DataRow("invalid", false)]
        [DataRow("invalid@", false)]
        [DataRow("@domain", false)]
        [DataRow("", false)]
        [DataRow(null, false)]
        public void Test_IsValidEmail(string email, bool expected)
        {
            var result = TestDb.IsValidEmail(email);

            Assert.AreEqual(expected, result);
        }

        [DataTestMethod]
        [DataRow("79991234567", true)]
        [DataRow("89001234567", true)]
        [DataRow("+79991234567", true)]
        [DataRow("123", false)]
        [DataRow("", false)]
        [DataRow(null, false)]
        public void Test_IsValidPhone(string phone, bool expected)
        {
            var result = TestDb.IsValidPhone(phone);

            Assert.AreEqual(expected, result);
        }

        // ==================== ТЕСТЫ СТАТИСТИКИ ====================

        [TestMethod]
        public void Test_GetTotalUsersCount()
        {
            var count = TestDb.GetTotalUsersCount();

            Assert.AreEqual(5, count);
        }

        [TestMethod]
        public void Test_GetMastersCount()
        {
            var count = TestDb.GetMastersCount();

            Assert.AreEqual(2, count);
        }

        [TestMethod]
        public void Test_GetClientsCount()
        {
            var count = TestDb.GetClientsCount();

            Assert.AreEqual(2, count);
        }

        [TestMethod]
        public void Test_GetTotalServicesCount()
        {
            var count = TestDb.GetTotalServicesCount();

            Assert.AreEqual(5, count);
        }

        [TestMethod]
        public void Test_GetTotalAppointmentsCount()
        {
            var count = TestDb.GetTotalAppointmentsCount();

            Assert.AreEqual(4, count);
        }

        [TestMethod]
        public void Test_GetTotalPaidAppointmentsCount()
        {
            var count = TestDb.GetTotalPaidAppointmentsCount();

            Assert.AreEqual(2, count);
        }

        [TestMethod]
        public void Test_GetTotalRevenue()
        {
            var revenue = TestDb.GetTotalRevenue();

            Assert.AreEqual(900 + 2000, revenue);
        }

        [TestMethod]
        public void Test_GetMostPopularService()
        {
            var service = TestDb.GetMostPopularService();

            Assert.IsNotNull(service);
            Assert.AreEqual(1, service.Id);
            Assert.AreEqual("Мужская стрижка", service.Name);
        }

        [TestMethod]
        public void Test_GetBestMaster()
        {
            var master = TestDb.GetBestMaster();

            Assert.IsNotNull(master);
            Assert.AreEqual(3, master.Id);
            Assert.AreEqual("Мастер Петр", master.Name);
        }

        [TestMethod]
        public void Test_GetMostActiveClient()
        {
            var client = TestDb.GetMostActiveClient();

            Assert.IsNotNull(client);
            Assert.AreEqual(4, client.Id);
            Assert.AreEqual("Клиент Анна", client.Name);
        }

        // ==================== ГРАНИЧНЫЕ ТЕСТЫ ====================

        [TestMethod]
        public void Test_Add100Users()
        {
            for (int i = 0; i < 100; i++)
            {
                TestDb.AddUser(new User { Name = $"User{i}", Email = $"user{i}@test.com", Phone = $"7999000{i:D4}", Role = "client", Password = "pass" });
            }

            // 5 начальных + 100 новых = 105
            Assert.AreEqual(105, TestDb.GetTotalUsersCount());
        }

        [TestMethod]
        public void Test_Add100Services()
        {
            for (int i = 0; i < 100; i++)
            {
                TestDb.AddService(new Service { Name = $"Service{i}", Category = "Test", Price = 1000, Duration = 30 });
            }

            // 5 начальных + 100 новых = 105
            Assert.AreEqual(105, TestDb.GetTotalServicesCount());
        }

        [TestMethod]
        public void Test_Add1000Appointments()
        {
            for (int i = 0; i < 1000; i++)
            {
                TestDb.AddAppointment(new Appointment { Date = DateTime.Today.AddDays(i % 30), Time = "10:00", UserId = 4, MasterId = 2, ServiceId = 1, OriginalPrice = 1000, FinalPrice = 1000, IsPaid = i % 2 == 0, IsValid = true });
            }

            // 4 начальных + 1000 новых = 1004
            Assert.AreEqual(1004, TestDb.GetTotalAppointmentsCount());
        }

        [TestMethod]
        public void Test_ClearAll_RemovesAllData()
        {
            TestDb.ClearAll();

            Assert.AreEqual(0, TestDb.Users.Count);
            Assert.AreEqual(0, TestDb.Services.Count);
            Assert.AreEqual(0, TestDb.Appointments.Count);
            Assert.AreEqual(0, TestDb.Promocodes.Count);
            Assert.AreEqual(0, TestDb.MasterServices.Count);
        }

        [TestMethod]
        public void Test_Initialize_ResetsData()
        {
            TestDb.ClearAll();
            TestDb.Initialize();

            Assert.AreEqual(5, TestDb.GetTotalUsersCount());
            Assert.AreEqual(5, TestDb.GetTotalServicesCount());
            Assert.AreEqual(4, TestDb.GetTotalAppointmentsCount());
            Assert.AreEqual(4, TestDb.GetAllPromocodes().Count);
        }

        // ==================== КРАЕВЫЕ СЛУЧАИ ====================

        [TestMethod]
        public void Test_UserWithSameEmail_ShouldBeAllowed()
        {
            var user1 = new User { Name = "User1", Email = "same@test.com", Phone = "79991111111", Role = "client", Password = "pass" };
            var user2 = new User { Name = "User2", Email = "same@test.com", Phone = "79992222222", Role = "client", Password = "pass" };

            TestDb.AddUser(user1);
            TestDb.AddUser(user2);

            Assert.AreEqual(2, TestDb.GetAllUsers().Count(u => u.Email == "same@test.com"));
        }

        [TestMethod]
        public void Test_UserWithVeryLongName_ShouldWork()
        {
            var longName = new string('X', 10000);
            var user = new User { Name = longName, Email = "long@test.com", Phone = "79991112233", Role = "client", Password = "pass" };
            var saved = TestDb.AddUser(user);

            Assert.AreEqual(10000, saved.Name.Length);
        }

        [TestMethod]
        public void Test_ServiceWithVeryLongName_ShouldWork()
        {
            var longName = new string('X', 10000);
            var service = new Service { Name = longName, Category = "Test", Price = 1000, Duration = 30 };
            var saved = TestDb.AddService(service);

            Assert.AreEqual(10000, saved.Name.Length);
        }

        [TestMethod]
        public void Test_AppointmentWithVeryLateTime_ShouldWork()
        {
            var appointment = new Appointment { Date = DateTime.Today, Time = "99:99", UserId = 4, MasterId = 2, ServiceId = 1, OriginalPrice = 1000, FinalPrice = 1000, IsPaid = false, IsValid = true };
            var saved = TestDb.AddAppointment(appointment);

            Assert.AreEqual("99:99", saved.Time);
        }
    }
}