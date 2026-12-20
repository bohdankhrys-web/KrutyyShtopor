using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace KrutyyShtopor
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            Proceed("page2.aspx");
        }

        protected void btnExisting_Click(object sender, EventArgs e)
        {
            Proceed("page5.aspx");
        }

        private void Proceed(string url)
        {
            if (!Page.IsValid)
            {
                RunScript("lockAndUnlock();");
                return;
            }

            Session["Name"] = txtName.Text.Trim();
            Session["Email"] = txtEmail.Text.Trim();

            RunScript("lockAndGo('" + url + "');");
        }

        private void RunScript(string js)
        {
            ClientScript.RegisterStartupScript(GetType(), "lockscript", js, true);
        }
    }
}