using System;
using System.Globalization;
using System.Web.UI.WebControls;

namespace KrutyyShtopor
{
    public partial class page3 : System.Web.UI.Page
    {
        private const int MaxCompanions = 10;

        protected void Page_Load(object sender, EventArgs e)
        {
            // на сторінку 3 можна потрапити тільки зі сторінки 2
            Nav.Require(this, "page2.aspx");

            if (!IsPostBack)
            {
                if (Session["From"] == null || Session["PhotoPath"] == null)
                    Response.Redirect("Default.aspx", true);

                imgPhoto.ImageUrl = (string)Session["PhotoPath"];
                lblName.Text = Server.HtmlEncode((string)Session["Name"]);
            }
        }

        // вартість перераховується після будь-якої події, тому завжди актуальна
        protected void Page_PreRender(object sender, EventArgs e)
        {
            lblPrice.Text = Calc().ToString("0.##", CultureInfo.InvariantCulture);
        }

        // Бізнес-клас: вік і багаж не впливають, тому вимикаємо їх
        protected void rblClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool economy = rblClass.SelectedValue == "Economy";
            rblAge.Enabled = economy;
            chkLuggage.Enabled = economy;
        }

        // кнопки ЗБІЛЬШИТИ / ЗМЕНШИТИ
        protected void Counter_Command(object sender, CommandEventArgs e)
        {
            TextBox box = e.CommandName == "C1" ? txtC1 : txtC2;
            int value = int.Parse(box.Text) + int.Parse((string)e.CommandArgument);

            if (value < 0)
                lblError.Text = "Кількість не може бути менше 0";
            else if (value > MaxCompanions)
                lblError.Text = "Максимальна кількість: " + MaxCompanions;
            else
                box.Text = value.ToString();

            // кнопки на 2 с блокуються і знову стають активними
            RunScript("lockAndUnlock();");
        }

        // базова вартість: квиток в один кінець, економ, дорослий, без багажу
        private decimal GetBase()
        {
            string from = (string)Session["From"];
            string to = (string)Session["To"];
            string other = from == "Київ" ? to : from;

            switch (other)
            {
                case "Гамбург": return 1000m;
                case "Прага": return 1500m;
                case "Бухарест": return 2000m;
                default: return 0m;
            }
        }

        private decimal Calc()
        {
            decimal b = GetBase();
            int c1 = int.Parse(txtC1.Text);   // супроводжуючі 2-7 років
            int c2 = int.Parse(txtC2.Text);   // супроводжуючі від 7 років
            decimal total;

            if (rblClass.SelectedValue == "Business")
            {
                total = 3m * b                    // пасажир
                      + c1 * 2.5m * b * 0.7m      // супроводжуючі 2-7
                      + c2 * 2.5m * b;            // супроводжуючі 7+
            }
            else
            {
                decimal passenger = b;
                if (rblAge.SelectedValue == "Child") passenger *= 0.8m;
                if (chkLuggage.Checked) passenger *= 1.25m;

                total = passenger
                      + c1 * b * 0.9m * 0.7m
                      + c2 * b * 0.9m;
            }

            // "туди і назад" = два перельоти
            if ((bool)Session["RoundTrip"]) total *= 2;

            return Math.Round(total, 2);
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            Session.Remove("OrderId");
            bool business = rblClass.SelectedValue == "Business";

            Session["TicketClass"] = business ? "Бізнес" : "Економ";
            Session["PassengerAge"] = business ? null : (rblAge.SelectedValue == "Child" ? "2-7" : "7+");
            Session["HasLuggage"] = !business && chkLuggage.Checked;
            Session["Comp2to7"] = int.Parse(txtC1.Text);
            Session["CompOver7"] = int.Parse(txtC2.Text);
            Session["Price"] = Calc();

            RunScript("lockAndGo('page4.aspx');");
        }

        private void RunScript(string js)
        {
            ClientScript.RegisterStartupScript(GetType(), "lockscript", js, true);
        }
    }
}