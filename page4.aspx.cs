using System;

namespace KrutyyShtopor
{
    public partial class page4 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // на сторінку 4 можна потрапити тільки зі сторінки 3
            Nav.Require(this, "page3.aspx");
            if (IsPostBack) return;

            if (Session["Price"] == null)
                Response.Redirect("Default.aspx", true);

            Order order = new Order
            {
                FullName = (string)Session["Name"],
                Email = (string)Session["Email"],
                PhotoPath = (string)Session["PhotoPath"],
                From = (string)Session["From"],
                To = (string)Session["To"],
                RoundTrip = (bool)Session["RoundTrip"],
                DateThere = (DateTime)Session["DateThere"],
                DateBack = (DateTime?)Session["DateBack"],
                TicketClass = (string)Session["TicketClass"],
                PassengerAge = (string)Session["PassengerAge"],
                HasLuggage = (bool)Session["HasLuggage"],
                Comp2to7 = (int)Session["Comp2to7"],
                CompOver7 = (int)Session["CompOver7"],
                Price = (decimal)Session["Price"]
            };

            // нове замовлення чи просто оновлення сторінки?
            if (Session["OrderId"] == null)
            {
                order.CreatedAt = DateTime.Now;
                order.Id = OrderStorage.Add(order);      // INSERT у базу, повертає номер

                Session["OrderId"] = order.Id;
                Session["OrderTime"] = order.CreatedAt;

                string info;
                bool ok = Mailer.Send(order.Email, "Ваше замовлення — Крутий Штопор",
                                      order.ToReport(), out info);
                Session["MailInfo"] = info;
                Session["MailOk"] = ok;
            }
            else
            {
                order.Id = (int)Session["OrderId"];
                order.CreatedAt = (DateTime)Session["OrderTime"];
            }

            imgPhoto.ImageUrl = order.PhotoPath;
            lblReport.Text = Server.HtmlEncode(order.ToReport()).Replace(Environment.NewLine, "<br />");

            lblMail.Text = Server.HtmlEncode((string)Session["MailInfo"]);
            lblMail.CssClass = (bool)Session["MailOk"] ? "ok" : "error";
        }
    }
}