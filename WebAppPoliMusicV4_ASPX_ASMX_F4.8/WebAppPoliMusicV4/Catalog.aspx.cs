using System;

namespace WebAppPoliMusicV4
{
    public partial class Catalog : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindData();
            }
        }

        /// <summary>Consume la operación Read() de WebServiceCatalog.asmx.</summary>
        private void BindData()
        {
            try
            {
                ServiceReferenceCatalog.Catalog[] items = new ServiceReferenceCatalog.WebServiceCatalogSoapClient().Read();
                gridViewCatalog.DataSource = items;
                gridViewCatalog.DataBind();
            }
            catch (Exception ex)
            {
                lblMessage.Text = ServiceMessage.From(ex);
            }
        }
    }
}
