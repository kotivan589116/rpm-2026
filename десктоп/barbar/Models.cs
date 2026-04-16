using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace barbar.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime Registration_Date { get; set; }
        public string Role { get; set; } // "клиент" или "мастер"
        public string Password { get; set; }
        public string Ava { get; set; }
        public DateTime B_Date { get; set; }

    }
    public class Promocode
    {
        [Key]
        public int Id { get; set; }
        public string Promocode_Name { get; set; }
        public string Description_Promocode { get; set; }
        public DateTime Expiry_Date { get; set; }

        // Новые поля
        public int Discount { get; set; } // Размер скидки в процентах
        public string Specialty { get; set; } // Специализация (барбер, визажист и т.д.)
        public int? ServiceId { get; set; } // ID услуги (внешний ключ)

        // Навигационное свойство
        [ForeignKey("ServiceId")]
        public virtual Service Service { get; set; }

        [NotMapped]
        public string DisplayName => $"• {Promocode_Name} - {Discount}% скидка на {Service?.Name?.Trim()} (до {Expiry_Date:dd.MM.yyyy})";
    }


    public class Service
    {
        [Key]
        public int Id { get; set; }
        public string Category { get; set; }
        public string Name { get; set; }
        public int Price { get; set; }
        public int Duration { get; set; }

        [NotMapped]
        public string DisplayName => $"• {Name} {Price} ({Duration})";
    }

    public enum AppointmentStatus
    {
        Не_оплачено,  // Обратите внимание на подчеркивание
        Оплачено      // Здесь нет подчеркивания
    }

    public class Appointment
    {
        [Key]
        public int Id { get; set; }
        public DateTime Appointment_Date { get; set; }
        public string Appointment_Time { get; set; }  // Изменено с DateTime на string
        public int ForPayment { get; set; }
        public int Discount_Applied { get; set; } = 0;
        public AppointmentStatus Status { get; set; }
        public bool Valid { get; set; }

        public int? User_Id { get; set; }
        public int? Master_Id { get; set; }
        public int? Service_Id { get; set; }
        public int? Promocode_Id { get; set; }

        [ForeignKey("User_Id")]
        public virtual User Client { get; set; }

        [ForeignKey("Master_Id")]
        public virtual User Master { get; set; }

        [ForeignKey("Service_Id")]
        public virtual Service Service { get; set; }

        [ForeignKey("Promocode_Id")]
        public virtual Promocode Promocode { get; set; }

        // Вспомогательное свойство для удобной работы с временем
        [NotMapped]
        public TimeSpan AppointmentTimeSpan
        {
            get => TimeSpan.TryParse(Appointment_Time, out var time) ? time : TimeSpan.Zero;
            set => Appointment_Time = value.ToString(@"hh\:mm");
        }
    }

    public class MasterService
    {
        [Key]
        public int Id { get; set; }

        public int Master_Id { get; set; }

        public int Service_Id { get; set; }

        [ForeignKey("Master_Id")]
        public virtual User Master { get; set; }

        [ForeignKey("Service_Id")]
        public virtual Service Service { get; set; }
    }

    public class MasterProfile
    {
        [Key]
        [Column("user_id")]
        public int User_Id { get; set; }

        [Column("type")]
        [MaxLength(255)]
        public string Type { get; set; }

        [Column("rating")]
        public decimal Rating { get; set; }

        [ForeignKey("User_Id")]
        public virtual User User { get; set; }
    }
}