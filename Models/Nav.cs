using System.IO;
using System.Web;
using System.Web.UI;

namespace KrutyyShtopor
{
    public static class Nav
    {
        // ім'я сторінки, з якої прийшов користувач (напр. "default.aspx")
        public static string Referrer(HttpRequest req)
        {
            if (req.UrlReferrer == null) return "";
            string path = req.UrlReferrer.AbsolutePath.TrimEnd('/');
            string name = Path.GetFileName(path).ToLowerInvariant();
            return name == "" ? "default.aspx" : name;   // корінь сайту = Default.aspx
        }

        // якщо прийшли не з дозволеної сторінки (або немає імені в Session), повертаємо на початок
        public static void Require(Page page, params string[] allowed)
        {
            if (page.IsPostBack) return;

            string r = Referrer(page.Request);
            bool ok = System.Array.IndexOf(allowed, r) >= 0
                      && page.Session["Name"] != null;
            if (!ok) page.Response.Redirect("Default.aspx", true);
        }
    }
}