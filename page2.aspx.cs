using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI.WebControls;

namespace KrutyyShtopor
{
    public partial class page2 : System.Web.UI.Page
    {
        private static readonly string[] Cities = { "Гамбург", "Київ", "Прага", "Бухарест" };
        private static readonly string[] Months =
        {
            "Січень", "Лютий", "Березень", "Квітень", "Травень", "Червень",
            "Липень", "Серпень", "Вересень", "Жовтень", "Листопад", "Грудень"
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            // на сторінку 2 можна потрапити зі сторінки 1 (і повернутися зі сторінки 3)
            Nav.Require(this, "default.aspx", "page3.aspx");

            if (!IsPostBack)
            {
                Session.Remove("PhotoPath");
                txtName.Text = (string)Session["Name"];

                foreach (string c in Cities) ddlFrom.Items.Add(c);
                ddlFrom.SelectedValue = "Київ";
                FillTo();

                FillDate(ddlDay, ddlMonth, ddlYear);
                FillDate(ddlDayBack, ddlMonthBack, ddlYearBack);
            }
            else if (fuPhoto.HasFile)
            {
                // файл приходить разом із будь-яким postback, зберігаємо одразу
                string err = SavePhoto();
                if (err == null)
                {
                    lblPhoto.CssClass = "ok";
                    lblPhoto.Text = " " + Server.HtmlEncode(fuPhoto.FileName) + " — завантажено";
                }
                else
                {
                    Session.Remove("PhotoPath");
                    lblPhoto.CssClass = "error";
                    lblPhoto.Text = " " + err;
                }
            }
        }

        // ---------- списки міст ----------
        private void FillTo()
        {
            ddlTo.Items.Clear();
            bool fromKyiv = ddlFrom.SelectedValue == "Київ";
            foreach (string c in Cities)
            {
                // з Києва: Гамбург, Прага, Бухарест; з іншого міста: тільки Київ
                if (fromKyiv ? c != "Київ" : c == "Київ") ddlTo.Items.Add(c);
            }
        }

        protected void ddlFrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillTo();
        }

        // ---------- тип рейсу ----------
        protected void rblTrip_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool roundTrip = rblTrip.SelectedValue == "2";
            ddlDayBack.Enabled = roundTrip;
            ddlMonthBack.Enabled = roundTrip;
            ddlYearBack.Enabled = roundTrip;
        }

        // ---------- дати ----------
        private void FillDate(DropDownList day, DropDownList month, DropDownList year)
        {
            for (int d = 1; d <= 31; d++) day.Items.Add(new ListItem(d.ToString(), d.ToString()));
            for (int m = 1; m <= 12; m++) month.Items.Add(new ListItem(Months[m - 1], m.ToString()));
            int y = DateTime.Today.Year;
            year.Items.Add(y.ToString());
            year.Items.Add((y + 1).ToString());

            day.SelectedValue = DateTime.Today.Day.ToString();
            month.SelectedValue = DateTime.Today.Month.ToString();
        }

        // повертає null, якщо такої дати не існує 
        private DateTime? GetDate(DropDownList day, DropDownList month, DropDownList year)
        {
            int d = int.Parse(day.SelectedValue);
            int m = int.Parse(month.SelectedValue);
            int y = int.Parse(year.SelectedValue);
            if (d > DateTime.DaysInMonth(y, m)) return null;
            return new DateTime(y, m, d);
        }

        // ---------- фото ----------
        private string SavePhoto()
        {
            try
            {
                using (System.Drawing.Image img = System.Drawing.Image.FromStream(fuPhoto.PostedFile.InputStream))
                {
                    bool isPng = img.RawFormat.Equals(ImageFormat.Png);
                    bool isJpg = img.RawFormat.Equals(ImageFormat.Jpeg);
                    if (!isPng && !isJpg)
                        return "Фото має бути у форматі JPEG або PNG";

                    if (img.Width < 100 || img.Height < 150 || img.Width > 200 || img.Height > 300)
                        return "Розмір фото має бути від 100x150 до 200x300 пікселів (у вас "
                               + img.Width + "x" + img.Height + ")";

                    string fileName = Guid.NewGuid().ToString("N") + (isPng ? ".png" : ".jpg");
                    fuPhoto.PostedFile.InputStream.Position = 0;
                    fuPhoto.SaveAs(Server.MapPath("~/Photos/" + fileName));
                    Session["PhotoPath"] = "~/Photos/" + fileName;
                    return null;
                }
            }
            catch (ArgumentException)
            {
                return "Файл не є коректним зображенням";
            }
        }

        
        protected void btnNext_Click(object sender, EventArgs e)
        {
            var errors = new List<string>();

            string name = txtName.Text.Trim();
            if (!Regex.IsMatch(name, @"^[A-Za-z]+\s[A-Za-z]+$"))
                errors.Add("Прізвище та ім’я мають бути латиницею, у форматі: Прізвище Ім’я");

            if (Session["PhotoPath"] == null)
                errors.Add("Завантажте коректну фотографію");

            bool roundTrip = rblTrip.SelectedValue == "2";

            DateTime? there = GetDate(ddlDay, ddlMonth, ddlYear);
            DateTime? back = null;

            if (there == null)
                errors.Add("Дата прямого рейсу не існує");
            else if (there.Value < DateTime.Today)
                errors.Add("Дата прямого рейсу не може бути в минулому");

            if (roundTrip)
            {
                back = GetDate(ddlDayBack, ddlMonthBack, ddlYearBack);
                if (back == null)
                    errors.Add("Дата зворотного рейсу не існує");
                else if (there != null && back.Value < there.Value)
                    errors.Add("Зворотний рейс не може бути раніше прямого");
            }

            if (errors.Count > 0)
            {
                lblError.Text = string.Join("<br />", errors);
                RunScript("lockAndUnlock();");
                return;
            }

            Session["Name"] = name;
            Session["From"] = ddlFrom.SelectedValue;
            Session["To"] = ddlTo.SelectedValue;
            Session["RoundTrip"] = roundTrip;
            Session["DateThere"] = there.Value;
            Session["DateBack"] = back;      

            RunScript("lockAndGo('page3.aspx');");
        }

        private void RunScript(string js)
        {
            ClientScript.RegisterStartupScript(GetType(), "lockscript", js, true);
        }
    }
}