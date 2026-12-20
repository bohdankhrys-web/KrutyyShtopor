using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;

namespace KrutyyShtopor
{
    // ---------- замовлення ----------
    public class Order
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public int Id { get; set; }                // номер видає база (IDENTITY)
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhotoPath { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public bool RoundTrip { get; set; }
        public DateTime DateThere { get; set; }
        public DateTime? DateBack { get; set; }
        public string TicketClass { get; set; }
        public string PassengerAge { get; set; }   // "2-7", "7+" або null (бізнес)
        public bool HasLuggage { get; set; }
        public int Comp2to7 { get; set; }          // у базі: ChildrenCount
        public int CompOver7 { get; set; }         // у базі: AdultsCount
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }

        // текстовий звіт: його показуємо на сторінці і шлемо на email
        public string ToReport()
        {
            string nl = Environment.NewLine;
            return "ЗАМОВЛЕННЯ № " + Id + nl
                 + "Пасажир: " + FullName + nl
                 + "Email: " + Email + nl
                 + "Маршрут: " + From + " → " + To + nl
                 + "Тип рейсу: " + (RoundTrip ? "туди і назад" : "в один кінець") + nl
                 + "Дата прямого рейсу: " + DateThere.ToString("dd.MM.yyyy") + nl
                 + "Дата зворотного рейсу: " + (DateBack.HasValue ? DateBack.Value.ToString("dd.MM.yyyy") : "—") + nl
                 + "Клас: " + TicketClass + nl
                 + "Вік пасажира: " + (PassengerAge == null ? "—" : PassengerAge) + nl
                 + "Багаж: " + (HasLuggage ? "так" : "ні") + nl
                 + "Супроводжуючі віком 2-7 років: " + Comp2to7 + nl
                 + "Супроводжуючі віком від 7 років: " + CompOver7 + nl
                 + "Вартість: " + Price.ToString("0.##", Inv) + " грн" + nl
                 + "Оформлено: " + CreatedAt.ToString("dd.MM.yyyy HH:mm");
        }

        private static string Clean(string s)
        {
            return (s ?? "").Replace("|", " ").Replace("\r", " ").Replace("\n", " ");
        }

        // стиснутий запис замовлення в один рядок: копія в Session між сторінками 6 і 7
        public string ToLine()
        {
            return string.Join("|", new string[]
            {
                Id.ToString(), Clean(FullName), Clean(Email), Clean(PhotoPath), From, To,
                RoundTrip ? "1" : "0",
                DateThere.ToString("yyyy-MM-dd", Inv),
                DateBack.HasValue ? DateBack.Value.ToString("yyyy-MM-dd", Inv) : "",
                TicketClass, PassengerAge ?? "", HasLuggage ? "1" : "0",
                Comp2to7.ToString(), CompOver7.ToString(),
                Price.ToString("0.##", Inv),
                CreatedAt.ToString("yyyy-MM-dd HH:mm:ss", Inv)
            });
        }

        public static Order FromLine(string line)
        {
            string[] p = line.Split('|');
            if (p.Length != 16) return null;

            return new Order
            {
                Id = int.Parse(p[0]),
                FullName = p[1],
                Email = p[2],
                PhotoPath = p[3],
                From = p[4],
                To = p[5],
                RoundTrip = p[6] == "1",
                DateThere = DateTime.ParseExact(p[7], "yyyy-MM-dd", Inv),
                DateBack = p[8] == "" ? (DateTime?)null : DateTime.ParseExact(p[8], "yyyy-MM-dd", Inv),
                TicketClass = p[9],
                PassengerAge = p[10] == "" ? null : p[10],
                HasLuggage = p[11] == "1",
                Comp2to7 = int.Parse(p[12]),
                CompOver7 = int.Parse(p[13]),
                Price = decimal.Parse(p[14], Inv),
                CreatedAt = DateTime.ParseExact(p[15], "yyyy-MM-dd HH:mm:ss", Inv)
            };
        }
    }

    // ---------- сховище: MSSQL ----------
    public static class OrderStorage
    {
        private static string ConnStr
        {
            get { return ConfigurationManager.ConnectionStrings["AirlineDB"].ConnectionString; }
        }

        private const string Columns =
            "Id, FullName, Email, PhotoPath, RouteFrom, RouteTo, IsRoundTrip, DepartureDate, ReturnDate, " +
            "TicketClass, PassengerAge, HasLuggage, ChildrenCount, AdultsCount, TotalPrice, CreatedAt";

        // додає замовлення, повертає номер, який видала база
        public static int Add(Order o)
        {
            const string sql =
                @"INSERT INTO dbo.Orders
                    (FullName, Email, PhotoPath, RouteFrom, RouteTo, IsRoundTrip, DepartureDate, ReturnDate,
                     TicketClass, PassengerAge, HasLuggage, ChildrenCount, AdultsCount, TotalPrice, CreatedAt)
                  VALUES
                    (@FullName, @Email, @PhotoPath, @RouteFrom, @RouteTo, @IsRoundTrip, @DepartureDate, @ReturnDate,
                     @TicketClass, @PassengerAge, @HasLuggage, @ChildrenCount, @AdultsCount, @TotalPrice, @CreatedAt);
                  SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@FullName", o.FullName);
                cmd.Parameters.AddWithValue("@Email", o.Email);
                cmd.Parameters.AddWithValue("@PhotoPath", (object)o.PhotoPath ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RouteFrom", o.From);
                cmd.Parameters.AddWithValue("@RouteTo", o.To);
                cmd.Parameters.AddWithValue("@IsRoundTrip", o.RoundTrip);
                cmd.Parameters.Add("@DepartureDate", SqlDbType.Date).Value = o.DateThere.Date;
                cmd.Parameters.Add("@ReturnDate", SqlDbType.Date).Value =
                    o.DateBack.HasValue ? (object)o.DateBack.Value.Date : DBNull.Value;
                cmd.Parameters.AddWithValue("@TicketClass", o.TicketClass);
                cmd.Parameters.AddWithValue("@PassengerAge", (object)o.PassengerAge ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@HasLuggage", o.HasLuggage);
                cmd.Parameters.AddWithValue("@ChildrenCount", o.Comp2to7);
                cmd.Parameters.AddWithValue("@AdultsCount", o.CompOver7);
                cmd.Parameters.AddWithValue("@TotalPrice", o.Price);
                cmd.Parameters.AddWithValue("@CreatedAt", o.CreatedAt);

                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public static List<Order> GetAll()
        {
            var list = new List<Order>();
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand("SELECT " + Columns + " FROM dbo.Orders ORDER BY CreatedAt DESC", conn))
            {
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read()) list.Add(Read(r));
                }
            }
            return list;
        }

        public static Order GetById(int id)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand("SELECT " + Columns + " FROM dbo.Orders WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    return r.Read() ? Read(r) : null;
                }
            }
        }

        public static void Delete(int id)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand("DELETE FROM dbo.Orders WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // рядок з бази -> об'єкт Order
        private static Order Read(SqlDataReader r)
        {
            return new Order
            {
                Id = (int)r["Id"],
                FullName = (string)r["FullName"],
                Email = (string)r["Email"],
                PhotoPath = r["PhotoPath"] as string,
                From = (string)r["RouteFrom"],
                To = (string)r["RouteTo"],
                RoundTrip = (bool)r["IsRoundTrip"],
                DateThere = (DateTime)r["DepartureDate"],
                DateBack = r["ReturnDate"] == DBNull.Value ? (DateTime?)null : (DateTime)r["ReturnDate"],
                TicketClass = (string)r["TicketClass"],
                PassengerAge = r["PassengerAge"] as string,
                HasLuggage = (bool)r["HasLuggage"],
                Comp2to7 = (int)r["ChildrenCount"],
                CompOver7 = (int)r["AdultsCount"],
                Price = (decimal)r["TotalPrice"],
                CreatedAt = r["CreatedAt"] == DBNull.Value ? DateTime.MinValue : (DateTime)r["CreatedAt"]
            };
        }
    }

    // ---------- пошта (без змін) ----------
    public static class Mailer
    {
        // true, якщо лист відправлено (або збережено у файл); info — текст для користувача
        public static bool Send(string to, string subject, string body, out string info)
        {
            try
            {
                string user = ConfigurationManager.AppSettings["SmtpUser"];
                string pass = ConfigurationManager.AppSettings["SmtpPassword"];
                string host = ConfigurationManager.AppSettings["SmtpHost"];
                int port = int.Parse(ConfigurationManager.AppSettings["SmtpPort"]);

                using (var msg = new MailMessage())
                {
                    msg.To.Add(to);
                    msg.Subject = subject;
                    msg.Body = body;
                    msg.SubjectEncoding = Encoding.UTF8;
                    msg.BodyEncoding = Encoding.UTF8;

                    if (string.IsNullOrEmpty(user))
                    {
                        // SMTP не налаштовано: кладемо лист як .eml у папку App_Data\mail
                        string dir = HttpContext.Current.Server.MapPath("~/App_Data/mail");
                        Directory.CreateDirectory(dir);
                        msg.From = new MailAddress("noreply@krutyy-shtopor.local");

                        using (var smtp = new SmtpClient())
                        {
                            smtp.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
                            smtp.PickupDirectoryLocation = dir;
                            smtp.Send(msg);
                        }
                        info = "SMTP не налаштовано, тому лист збережено у файл у папці App_Data\\mail";
                        return true;
                    }

                    msg.From = new MailAddress(user, "Крутий Штопор");
                    using (var smtp = new SmtpClient(host, port))
                    {
                        smtp.EnableSsl = true;
                        smtp.Credentials = new NetworkCredential(user, pass);
                        smtp.Send(msg);
                    }
                    info = "Звіт надіслано на " + to;
                    return true;
                }
            }
            catch (Exception ex)
            {
                info = "Не вдалося надіслати лист: " + ex.Message;
                return false;
            }
        }
    }
}