using System;
using System.Collections.Generic;

namespace KrutyyShtopor
{
    public partial class page5 : System.Web.UI.Page
    {
        // true: показуємо тільки замовлення з емейлом, введеним на сторінці 1
        // false: показуємо всі замовлення з файлу
        private const bool OnlyMine = true;

        protected void Page_Load(object sender, EventArgs e)
        {
            // на сторінку 5 можна потрапити зі сторінки 1 (і повернутися зі сторінки 6)
            Nav.Require(this, "default.aspx", "page6.aspx");

            if (!IsPostBack) BindOrders();
        }

        private void BindOrders()
        {
            string email = (string)Session["Email"];
            var list = new List<Order>();

            foreach (Order o in OrderStorage.GetAll())
            {
                if (!OnlyMine || string.Equals(o.Email, email, StringComparison.OrdinalIgnoreCase))
                    list.Add(o);
            }

            // нові замовлення зверху
            list.Sort((a, b) => b.CreatedAt.CompareTo(a.CreatedAt));

            rptOrders.DataSource = list;
            rptOrders.DataBind();

            bool has = list.Count > 0;
            rptOrders.Visible = has;
            lblEmpty.Visible = !has;
        }

        // повна інформація по замовленню для комірки таблиці
        protected string Details(object item)
        {
            Order o = (Order)item;
            return Server.HtmlEncode(o.ToReport()).Replace(Environment.NewLine, "<br />");
        }

        // кнопка ВИЛУЧИТИ
        protected void rptOrders_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Remove") return;

            Session["DeleteId"] = (string)e.CommandArgument;
            RunScript("lockAndGo('page6.aspx');");
        }

        private void RunScript(string js)
        {
            ClientScript.RegisterStartupScript(GetType(), "lockscript", js, true);
        }
    }
}