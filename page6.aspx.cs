using System;
using System.IO;

namespace KrutyyShtopor
{
    public partial class page6 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // на сторінку 6 можна потрапити тільки зі сторінки 5
            Nav.Require(this, "page5.aspx");
            if (IsPostBack) return;

            if (Session["DeleteId"] == null)
                Response.Redirect("Default.aspx", true);

            Order order = FindOrder((string)Session["DeleteId"]);
            if (order == null)
                Response.Redirect("page5.aspx", true);   // замовлення вже не існує

            imgPhoto.ImageUrl = order.PhotoPath;
            lblReport.Text = Server.HtmlEncode(order.ToReport()).Replace(Environment.NewLine, "<br />");
        }

        private Order FindOrder(string id)
        {
            int number;
            if (!int.TryParse(id, out number)) return null;
            return OrderStorage.GetById(number);
        }

        // кнопка ВИЛУЧИТИ
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            Order order = FindOrder((string)Session["DeleteId"]);

            if (order == null)
            {
                lblError.Text = "Замовлення не знайдено (можливо, його вже вилучено)";
                RunScript("lockAndUnlock();");
                return;
            }

            OrderStorage.Delete(order.Id);        // DELETE з бази
            TryDeletePhoto(order.PhotoPath);      // і файл фото

            // дані для звіту на сторінці 7
            Session["RemovedLine"] = order.ToLine();
            Session.Remove("RemovedMailDone");
            Session.Remove("DeleteId");

            RunScript("lockAndGo('page7.aspx');");
        }

        private void TryDeletePhoto(string virtualPath)
        {
            try
            {
                string photosDir = Server.MapPath("~/Photos") + Path.DirectorySeparatorChar;
                string full = Path.GetFullPath(Server.MapPath(virtualPath));

                // видаляємо лише файли всередині папки Photos
                if (full.StartsWith(photosDir, StringComparison.OrdinalIgnoreCase) && File.Exists(full))
                    File.Delete(full);
            }
            catch (Exception)
            {
                // якщо фото видалити не вдалося, це не критично
            }
        }

        private void RunScript(string js)
        {
            ClientScript.RegisterStartupScript(GetType(), "lockscript", js, true);
        }
    }
}