using System;

namespace KrutyyShtopor
{
    public partial class page7 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // на сторінку 7 можна потрапити тільки зі сторінки 6
            Nav.Require(this, "page6.aspx");
            if (IsPostBack) return;

            string line = (string)Session["RemovedLine"];
            if (line == null)
                Response.Redirect("Default.aspx", true);

            Order order = Order.FromLine(line);
            if (order == null)
                Response.Redirect("Default.aspx", true);

            string report = order.ToReport();

            // лист шлемо лише один раз (оновлення сторінки його не повторює)
            if (Session["RemovedMailDone"] == null)
            {
                string to = (string)Session["Email"] ?? order.Email;
                string body = "Замовлення вилучено." + Environment.NewLine
                            + Environment.NewLine + report;

                string info;
                bool ok = Mailer.Send(to, "Замовлення вилучено — Крутий Штопор", body, out info);

                Session["RemovedMailDone"] = true;
                Session["RemovedMailInfo"] = info;
                Session["RemovedMailOk"] = ok;
            }

            lblReport.Text = Server.HtmlEncode(report).Replace(Environment.NewLine, "<br />");
            lblMail.Text = Server.HtmlEncode((string)Session["RemovedMailInfo"]);
            lblMail.CssClass = (bool)Session["RemovedMailOk"] ? "ok" : "error";
        }
    }
}